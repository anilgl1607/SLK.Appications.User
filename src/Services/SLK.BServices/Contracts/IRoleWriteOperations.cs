using System.Threading;
using System.Threading.Tasks;
using SLK.Models;

namespace SLK.BServices.Contracts
{
    public interface IRoleWriteOperations
    {
        Task<RoleModel> AddRoleAsync(RoleModel roleModel, CancellationToken cancellationToken);
        Task<RoleModel> UpdateRoleAsync(RoleModel roleModel, CancellationToken cancellationToken);
        Task<bool> DeleteRoleAsync(long roleId, CancellationToken cancellationToken);
    }
}
