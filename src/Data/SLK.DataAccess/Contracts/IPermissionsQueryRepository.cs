using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SLK.Dto;

namespace SLK.DataAccess.Repositories.Contracts
{
    public interface IPermissionsQueryRepository
    {
        Task<IList<SidebarMenuDto>> GetSidebarMenuByRoleIdAsync(long roleId, CancellationToken cancellationToken = default);
        Task<IList<SidebarMenuDto>> GetSidebarMenuByUserIdAsync(long userId, CancellationToken cancellationToken = default);
        Task<IList<SidebarMenuDto>> GetAllPermissionsAsync(CancellationToken cancellationToken = default);
        Task<PermissionsDto?> GetPermissionByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<IList<PermissionsDto>> GetPermissionsByTypeAsync(PermissionTypes type, CancellationToken cancellationToken = default);
    }
}

