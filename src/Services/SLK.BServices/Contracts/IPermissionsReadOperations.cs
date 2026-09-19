using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SLK.Models;

namespace SLK.BServices.Contracts
{
    public interface IPermissionsReadOperations
    {
        Task<IList<long>> GetPermissionsByRoleIdAsync(long roleId, CancellationToken cancellationToken = default);
        Task<IList<long>> GetPermissionsByUserIdAsync(long userId, CancellationToken cancellationToken = default);
        Task<IList<SidebarMenuModel>> GetAllPermissionsAsync(CancellationToken cancellationToken = default);
        Task<PermissionsModel?> GetPermissionByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<IList<PermissionsModel>> GetPermissionsByTypeAsync(PermissionTypes type, CancellationToken cancellationToken = default);
    }
}

