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
                                            RoleId = ul.RoleId                                            
                                        }).FirstOrDefaultAsync(cancellationToken)??(UserDto)null!;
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
                                RoleId=ul.RoleId,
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

        public async Task<UserBranchAssignmentOverviewDto> GetUserBranchAssignmentsAsync(
            string? status,
            long? branchId,
            long? roleId,
            string? searchTerm,
            CancellationToken cancellationToken = default)
        {
            var overview = new UserBranchAssignmentOverviewDto();

            await UseReaderContextAsync(async ctx =>
            {
                var usersQuery = from u in ctx.Users.AsNoTracking()
                                 join ul in ctx.UserLogins.AsNoTracking() on u.Id equals ul.UserId
                                 join r in ctx.Roles.AsNoTracking() on ul.RoleId equals r.Id
                                 where ul.Status == 0 && r.Status == 0
                                 select new
                                 {
                                     UserId = u.Id,
                                     UserLoginId = ul.Id,
                                     LoginUserName = ul.UserLoginName,
                                     FirstName = u.FirstName,
                                     LastName = u.LastName,
                                     Email = u.Email,
                                     ContactNumber = u.ContactNumber,
                                     RoleId = ul.RoleId,
                                     Role = r.Name,
                                     Status = ul.Status
                                 };

                if (roleId.HasValue && roleId.Value > 0)
                {
                    usersQuery = usersQuery.Where(x => x.RoleId == roleId.Value);
                }

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    var term = searchTerm.Trim().ToLower();
                    usersQuery = usersQuery.Where(x =>
                        (x.LoginUserName != null && x.LoginUserName.ToLower().Contains(term)) ||
                        (x.FirstName != null && x.FirstName.ToLower().Contains(term)) ||
                        (x.LastName != null && x.LastName.ToLower().Contains(term)) ||
                        (x.Email != null && x.Email.ToLower().Contains(term)));
                }

                var userList = await usersQuery.ToListAsync(cancellationToken);

                if (userList.Count == 0)
                {
                    return;
                }

                var assignments = await (from ba in ctx.BranchAssignings.AsNoTracking()
                                         join b in ctx.Branches.AsNoTracking() on ba.BranchId equals b.Id
                                         where b.Status == 0
                                         select new
                                         {
                                             ba.UserId,
                                             BranchId = b.Id,
                                             BranchName = b.Name,
                                             BranchCode = b.Code
                                         }).ToListAsync(cancellationToken);

                var assignmentsByUserId = assignments
                    .GroupBy(a => a.UserId)
                    .ToDictionary(g => g.Key, g => g.Select(x => new BranchSummaryDto
                    {
                        BranchId = x.BranchId,
                        Name = x.BranchName,
                        Code = x.BranchCode
                    }).DistinctBy(b => b.BranchId).ToList());

                var normStatus = status?.Trim().ToLowerInvariant() ?? "all";

                foreach (var user in userList)
                {
                    var userBranches = new List<BranchSummaryDto>();
                    if (assignmentsByUserId.TryGetValue(user.UserLoginId, out var branchesByLoginId))
                    {
                        userBranches.AddRange(branchesByLoginId);
                    }
                    if (assignmentsByUserId.TryGetValue(user.UserId, out var branchesByUserId))
                    {
                        foreach (var b in branchesByUserId)
                        {
                            if (!userBranches.Any(ub => ub.BranchId == b.BranchId))
                            {
                                userBranches.Add(b);
                            }
                        }
                    }

                    bool isAssigned = branchId.HasValue && branchId.Value > 0
                        ? userBranches.Any(b => b.BranchId == branchId.Value)
                        : userBranches.Count > 0;

                    var item = new UserBranchAssignmentItemDto
                    {
                        Id = user.UserId,
                        LoginUserName = user.LoginUserName,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Email = user.Email,
                        ContactNumber = user.ContactNumber,
                        RoleId = user.RoleId,
                        Role = user.Role,
                        Status = user.Status,
                        IsBranchAssigned = isAssigned,
                        AssignedBranches = userBranches
                    };

                    if (isAssigned)
                    {
                        overview.TotalAssigned++;
                        if (normStatus == "all" || normStatus == "assigned")
                        {
                            overview.AssignedUsers.Add(item);
                        }
                    }
                    else
                    {
                        overview.TotalUnassigned++;
                        if (normStatus == "all" || normStatus == "unassigned")
                        {
                            overview.UnassignedUsers.Add(item);
                        }
                    }
                }
            });

            return overview;
        }
    }
}
