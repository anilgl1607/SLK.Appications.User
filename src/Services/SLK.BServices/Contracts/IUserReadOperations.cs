using System;
using System.Collections.Generic;
using System.Text;

using System.Threading;
using System.Threading.Tasks;
using Core.Data.Models;
using SLK.Models;

namespace SLK.Services.Operations.Contracts
{
    public interface IUserReadOperations
    {
        Task<UserModel?> GetUserByIdAsync(long id, CancellationToken cancellationToken);
        Task<PaginatedResultModel<SearchUserResultModel>> SearchUsers(FilterRequestModel filterRequest, CancellationToken cancellationToken);
        Task<System.Collections.Generic.IList<UserModel>> GetAllUsersAsync(CancellationToken cancellationToken);
        Task<UserBranchAssignmentOverviewModel> GetUserBranchAssignmentsAsync(
            string? status,
            long? branchId,
            long? roleId,
            string? searchTerm,
            CancellationToken cancellationToken = default);
    }
}
