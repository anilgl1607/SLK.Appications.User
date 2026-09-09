using Core.Data;
using Core.Data.Dto;
using Core.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SLK.DataAccess.MappingProfiles;
using SLK.DataAccess.Repositories.Contracts;
using SLK.Dto;
using SLK.EfCore;

namespace SLK.DataAccess.Repositories.Providers
{
    public class BranchQueryRepository : CommonContext<UserContext>, IBranchQueryRepository
    {
        private readonly IEntityMapper _entityMapper;

        public BranchQueryRepository(
            IConnectionStringProvider connectionStringProvider,
            ILoggerFactory loggerFactory,
            IEntityMapper entityMapper) : base(connectionStringProvider, loggerFactory, "UserReadOnly")
        {
            _entityMapper = entityMapper;
        }

        protected override UserContext GetContext(string connectionString, ILoggerFactory loggerFactory)
        {
            return new UserContext(connectionString, loggerFactory);
        }

        public async Task<BranchDto?> GetBranchByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            BranchDto? branchDto = null;
            await UseReaderContextAsync(async ctx =>
            {
                var branchEntity = await ctx.Branches.AsNoTracking()
                    .FirstOrDefaultAsync(b => b.Id == id && b.Status == 0, cancellationToken);

                if (branchEntity != null)
                {
                    branchDto = _entityMapper.ToDto(branchEntity);
                }
            });
            return branchDto;
        }

        public async Task<PaginatedResultDto<SearchBranchResultDto>> SearchBranchesAsync(FilterRequestDto requestDto, CancellationToken cancellationToken = default)
        {
            if (requestDto.FilterGroups?.FilterConditions != null &&
                requestDto.FilterGroups.FilterConditions.SelectMany(g => g.TextSearch).Any(f => f.FieldName?.ToLower() == "excluded"))
            {
                requestDto.FilterGroups.FilterConditions = requestDto.FilterGroups.FilterConditions
                                .Select(condition =>
                                {
                                    condition.TextSearch = condition.TextSearch.Where(t => t.FieldName?.ToLower() != "excluded").ToList();
                                    return condition;
                                }).ToList();
            }

            return await GetSearchBranchResultAsync(requestDto);
        }

        private async Task<PaginatedResultDto<SearchBranchResultDto>> GetSearchBranchResultAsync(FilterRequestDto requestDto)
        {
            var result = new PaginatedResultDto<SearchBranchResultDto>();

            await UseReaderContextAsync(async (ctx) =>
            {
                var query = from b in ctx.Branches.AsNoTracking()
                                        join p in ctx.Branches.AsNoTracking() on b.ParentBranchId equals p.Id into parentGroup
                                        from p in parentGroup.DefaultIfEmpty() // This turns the inner join into a Left Join
                                        select new SearchBranchResultDto
                                        {
                                            Id = b.Id,
                                            Code = b.Code,
                                            Name = b.Name,
                                            Email = b.Email,
                                            BranchContactNumber = b.ContactNumber,
                                            BranchHeadName = b.BranchHead,
                                            IsParent = b.IsParent,
                                            Status = b.Status,
                                            // Handled null safely for branches without parents
                                            PraentBranchName = p != null ? p.Name : string.Empty
                                        };

                var filterResults = ExpressionBuilder.GenerateQuery<SearchBranchResultDto>(requestDto.FilterGroups!, null!);
                if (filterResults != null)
                {
                    query = query.Where(filterResults);
                    var generatedQuery = DbUtility.ApplySort(requestDto.Sort, query);
                    var paginationModel = requestDto.Pagination != null ? new Core.Data.Models.PaginationModel
                    {
                        Skip = requestDto.Pagination.Skip,
                        Take = requestDto.Pagination.Take,
                        TotalCountRequired = requestDto.Pagination.TotalCountRequired
                    } : Core.Data.Models.PaginationModel.Default;
                    result = await GetPaginatedResultAsync(generatedQuery, paginationModel);
                }
                else
                {
                    result = new PaginatedResultDto<SearchBranchResultDto>
                    {
                        TotalCount = 0,
                        Items = new List<SearchBranchResultDto>()
                    };
                }
            });
            return result;
        }

        public async Task<IList<BranchDto>> GetAllBranchesAsync(CancellationToken cancellationToken = default)
        {
            var result = new List<BranchDto>();
            await UseReaderContextAsync(async ctx =>
            {
                result = await ctx.Branches.AsNoTracking()
                    .Where(b => b.Status == 0)
                    .Select(b => new BranchDto
                    {
                        Id = b.Id,
                        Code = b.Code,
                        Name = b.Name,
                        Email = b.Email
                    })
                    .ToListAsync(cancellationToken);
            });
            return result;
        }

        public async Task<IList<BranchDto>> GetBranchesByUserIdAsync(long userId, CancellationToken cancellationToken = default)
        {
            var result = new List<BranchDto>();
            await UseReaderContextAsync(async ctx =>
            {
                var userLogin = await ctx.UserLogins.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == userId || u.Id == userId, cancellationToken);
                if (userLogin == null)
                {
                    return;
                }

                result = await (from b in ctx.Branches.AsNoTracking()
                                join a in ctx.BranchAssignings.AsNoTracking() on b.Id equals a.BranchId
                                where b.Status == 0 && a.UserId == userLogin.Id
                                select new BranchDto
                                {
                                    Id = b.Id,
                                    Code = b.Code,
                                    Name = b.Name,
                                    Email = b.Email,
                                    Address = b.Address,
                                    IsParent = b.IsParent,
                                    BranchContactNumber = b.ContactNumber,
                                    BranchHeadName = b.BranchHead
                                }).ToListAsync(cancellationToken);
            });
            return result;
        }
    }
}

