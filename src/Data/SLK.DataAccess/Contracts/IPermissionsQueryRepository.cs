using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SLK.Dto;

namespace SLK.DataAccess.Repositories.Contracts
{
    public interface IPermissionsQueryRepository
    {
        Task<IList<long>> GetPermissionsByRoleIdAsync(long roleId, CancellationToken cancellationToken = default);
        Task<IList<long>> GetPermissionsByUserIdAsync(long userId, CancellationToken cancellationToken = default);
        Task<IList<SidebarMenuDto>> GetAllPermissionsAsync(CancellationToken cancellationToken = default);
        Task<PermissionsDto?> GetPermissionByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<IList<PermissionsDto>> GetPermissionsByTypeAsync(PermissionTypes type, CancellationToken cancellationToken = default);
    }
}

