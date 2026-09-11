using Core.Data;
using Core.Data.Dto;
using Core.Data.Interfaces;
using Core.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SLK.DataAccess.MappingProfiles;
using SLK.DataAccess.Repositories.Contracts;
using SLK.Dto;
using SLK.EfCore;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace SLK.DataAccess.Repositories.Providers
{
    public class UserQueryRepository : CommonContext<UserContext>, IUserQueryRepository
    {
        private readonly IEntityMapper _entityMapper;

        public UserQueryRepository(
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

        public async Task<UserDto?> GetUserByIdAsync(long id, CancellationToken cancellationToken)
        {
            UserDto userDto = null!;
            await UseReaderContextAsync(async ctx =>
            {
                userDto = await (from u in ctx.Users.AsNoTracking()
                                 join ul in ctx.UserLogins.AsNoTracking() on u.Id equals ul.UserId
                                 join r in ctx.Roles.AsNoTracking() on ul.RoleId equals r.Id
                                 where u.Id == id && ul.Status == 0
                                 select new UserDto
                                 {
                                     Id = u.Id,
                                     LoginUserName = ul.UserLoginName,
                                     FirstName = u.FirstName,
                                     LastName = u.LastName,
                                     Email = u.Email,
                                     ContactNumber = u.ContactNumber,
                                     Dob = u.Dob,
                                     Gender = u.Gender,
                                     Address = u.Address,
                                     RoleId = ul.RoleId,
                                     RoleName = r.Name,
                                 }).FirstOrDefaultAsync(cancellationToken) ?? (UserDto)null!;
            });
            return userDto;
        }

        public async Task<PaginatedResultDto<SearchUserResultDto>> SearchUsers(FilterRequestDto requestDto, CancellationToken cancellationToken)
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

            return await GetSearchUserResult(requestDto);
        }

        private async Task<PaginatedResultDto<SearchUserResultDto>> GetSearchUserResult(FilterRequestDto requestDto)
        {
            var result = new PaginatedResultDto<SearchUserResultDto>();

            await UseReaderContextAsync(async (ctx) =>
            {
                var query = from u in ctx.Users.AsNoTracking()
                            join ul in ctx.UserLogins.AsNoTracking() on u.Id equals ul.UserId
                            join r in ctx.Roles.AsNoTracking() on ul.RoleId equals r.Id
                            select new SearchUserResultDto
                            {
                                Id = u.Id,
                                LoginUserName = ul.UserLoginName,
                                Role = r.Name,
                                RoleName = r.Name,
                                RoleId = ul.RoleId,
                                FirstName = u.FirstName,
                                LastName = u.LastName,
                                Email = u.Email,
                                ContactNumber = u.ContactNumber,
                                Dob = u.Dob,
                                Status = ul.Status
                            };

                var filterResults = ExpressionBuilder.GenerateQuery<SearchUserResultDto>(requestDto.FilterGroups!, null!);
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
                    result = new PaginatedResultDto<SearchUserResultDto>
                    {
                        TotalCount = 0,
                        Items = new List<SearchUserResultDto>()
                    };
                }
            });
            return result;
        }

        public async Task<IList<UserDto>> GetAllUsersAsync(CancellationToken cancellationToken)
        {
            var result = new List<UserDto>();
            await UseReaderContextAsync(async ctx =>
            {
                result = await (from u in ctx.Users.AsNoTracking()
                                join ul in ctx.UserLogins.AsNoTracking() on u.Id equals ul.UserId
                                where ul.Status == 0
                                select new UserDto
                                {
                                    Id = u.Id,
                                    LoginUserName = ul.UserLoginName,
                                    FirstName = u.FirstName,
                                    LastName = u.LastName,
                                    Email = u.Email,
                                    ContactNumber = u.ContactNumber,
                                    Dob = u.Dob,
                                    Gender = u.Gender,
                                    Address = u.Address,
                                    RoleId = ul.RoleId
                                }).ToListAsync(cancellationToken);
            });
            return result;
        }

        public async Task<PaginatedResultDto<SearchBranchUserResultDto>> SearchBranchUsersAsync(FilterRequestDto filterRequest, CancellationToken cancellationToken = default)
        {
            if (filterRequest.FilterGroups?.FilterConditions != null &&
                filterRequest.FilterGroups.FilterConditions.SelectMany(g => g.TextSearch).Any(f => f.FieldName?.ToLower() == "excluded"))
            {
                filterRequest.FilterGroups.FilterConditions = filterRequest.FilterGroups.FilterConditions
                                .Select(condition =>
                                {
                                    condition.TextSearch = condition.TextSearch.Where(t => t.FieldName?.ToLower() != "excluded").ToList();
                                    return condition;
                                }).ToList();
            }

            return await GetSearchBranchUsersResultAsync(filterRequest);
        }

        private async Task<PaginatedResultDto<SearchBranchUserResultDto>> GetSearchBranchUsersResultAsync(FilterRequestDto filterRequest)
        {
            var response = new PaginatedResultDto<SearchBranchUserResultDto>();

            await UseReaderContextAsync(async (ctx) =>
            {
                var query = from u in ctx.Users.AsNoTracking()
                            join ul in ctx.UserLogins.AsNoTracking() on u.Id equals ul.UserId
                            join r in ctx.Roles.AsNoTracking() on ul.RoleId equals r.Id
                            join ba in ctx.BranchAssignings.AsNoTracking() on ul.Id equals ba.UserId into branchGroup
                            from ba in branchGroup.DefaultIfEmpty()
                            join b in ctx.Branches.AsNoTracking() on ba.BranchId equals b.Id into bGroup
                            from b in bGroup.Where(x => x.Status == 0).DefaultIfEmpty()
                            where ul.Status == 0
                            select new SearchBranchUserResultDto
                            {
                                Id = u.Id,
                                LoginUserName = ul.UserLoginName,
                                RoleId = ul.RoleId,
                                Role = r.Name,
                                RoleName = r.Name,
                                FirstName = u.FirstName,
                                LastName = u.LastName,
                                Email = u.Email,
                                ContactNumber = u.ContactNumber,
                                Dob = u.Dob,
                                Status = ul.Status,
                                IsBranchUser = ba != null && b != null,
                                BranchId = b != null ? b.Id : null,
                                BranchName = b != null ? b.Name : null
                            };

                var filterResults = ExpressionBuilder.GenerateQuery<SearchBranchUserResultDto>(filterRequest.FilterGroups!, null!);
                if (filterResults != null)
                {
                    query = query.Where(filterResults);
                    var generatedQuery = DbUtility.ApplySort(filterRequest.Sort, query);
                    var paginationModel = filterRequest.Pagination != null ? new Core.Data.Models.PaginationModel
                    {
                        Skip = filterRequest.Pagination.Skip,
                        Take = filterRequest.Pagination.Take,
                        TotalCountRequired = filterRequest.Pagination.TotalCountRequired
                    } : Core.Data.Models.PaginationModel.Default;
                    response = await GetPaginatedResultAsync(generatedQuery, paginationModel);
                }
                else
                {
                    response = new PaginatedResultDto<SearchBranchUserResultDto>
                    {
                        TotalCount = 0,
                        Items = new List<SearchBranchUserResultDto>()
                    };
                }
            });
            return response;
        }
    }
}
