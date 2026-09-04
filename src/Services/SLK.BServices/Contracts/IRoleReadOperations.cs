using System.Threading;
using System.Threading.Tasks;
using Core.Data.Models;
using SLK.Models;

namespace SLK.Services.Operations.Contracts
{
    public interface IRoleReadOperations
    {
        Task<RoleModel?> GetRoleByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<PaginatedResultModel<SearchRoleResultModel>> SearchRolesAsync(FilterRequestModel filterRequest, CancellationToken cancellationToken = default);
        Task<System.Collections.Generic.IList<RoleModel>> GetAllRolesAsync(CancellationToken cancellationToken = default);
    }
}

