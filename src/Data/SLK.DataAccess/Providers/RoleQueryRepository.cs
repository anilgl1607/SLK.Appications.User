using Core.Data;
using Core.Data.Dto;
using Core.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SLK.DataAccess.MappingProfiles;
using SLK.DataAccess.Repositories.Contracts;
using SLK.Dto;
using SLK.EfCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace SLK.DataAccess.Repositories.Providers
{
    public class RoleQueryRepository : CommonContext<UserContext>, IRoleQueryRepository
    {
        private readonly IEntityMapper _entityMapper;

        public RoleQueryRepository(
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

        public async Task<RoleDto?> GetRoleByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            RoleDto? roleDto = null;
            await UseReaderContextAsync(async ctx =>
            {
                var roleEntity = await ctx.Roles.AsNoTracking()
                    .FirstOrDefaultAsync(b => b.Id == id && b.Status == 0, cancellationToken);

                if (roleEntity != null)
                {
                    roleDto = _entityMapper.ToDto(roleEntity);
                }
            });
            return roleDto;
        }

        public async Task<PaginatedResultDto<SearchRoleResultDto>> SearchRolesAsync(FilterRequestDto requestDto, CancellationToken cancellationToken = default)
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

            return await GetSearchRoleResultAsync(requestDto);
        }

        private async Task<PaginatedResultDto<SearchRoleResultDto>> GetSearchRoleResultAsync(FilterRequestDto requestDto)
        {
            var result = new PaginatedResultDto<SearchRoleResultDto>();

            await UseReaderContextAsync(async (ctx) =>
            {
                var query = from r in ctx.Roles.AsNoTracking()
                            where r.Status == 0
                            select new SearchRoleResultDto
                            {
                                Id = r.Id,
                                Code = r.Code,
                                Name = r.Name,
                                Description = r.Description,
                                Rank = r.Rank
                            };

                var filterResults = ExpressionBuilder.GenerateQuery<SearchRoleResultDto>(requestDto.FilterGroups!, null!);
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
                    result = new PaginatedResultDto<SearchRoleResultDto>
                    {
                        TotalCount = 0,
                        Items = new List<SearchRoleResultDto>()
                    };
                }
            });
            return result;
        }

        public async Task<System.Collections.Generic.IList<RoleDto>> GetAllRolesAsync(CancellationToken cancellationToken = default)
        {
            var result = new System.Collections.Generic.List<RoleDto>();
            await UseReaderContextAsync(async ctx =>
            {
                var roles = await ctx.Roles.AsNoTracking()
                    .Where(r => r.Status == 0)
                    .ToListAsync(cancellationToken);

                result = roles.Select(r => _entityMapper.ToDto(r)).ToList();
            });
            return result;
        }
    }
}

