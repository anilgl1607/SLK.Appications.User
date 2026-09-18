using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SLK.Models;

namespace SLK.BServices.Contracts
{
    public interface IPermissionsReadOperations
    {
        Task<IList<SidebarMenuModel>> GetSidebarMenuByRoleIdAsync(long roleId, CancellationToken cancellationToken = default);
        Task<IList<SidebarMenuModel>> GetSidebarMenuByUserIdAsync(long userId, CancellationToken cancellationToken = default);
        Task<IList<PermissionsModel>> GetAllPermissionsAsync(CancellationToken cancellationToken = default);
        Task<PermissionsModel?> GetPermissionByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<IList<PermissionsModel>> GetPermissionsByTypeAsync(PermissionTypes type, CancellationToken cancellationToken = default);
    }
}

