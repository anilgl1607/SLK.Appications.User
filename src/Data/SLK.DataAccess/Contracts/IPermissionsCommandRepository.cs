using System.Threading;
using System.Threading.Tasks;
using SLK.Dto;

namespace SLK.DataAccess.Contracts
{
    public interface IPermissionsCommandRepository
    {
        Task<PermissionsDto> AddPermissionsAsync(PermissionsDto permissionsDto, CancellationToken cancellationToken);
        Task<PermissionsDto> UpdatePermissionsAsync(PermissionsDto permissionsDto, CancellationToken cancellationToken);
        Task<bool> PermissionStatusChangeAsync(long permissionId, int status, CancellationToken cancellationToken);
        Task<bool> AssignPermissionsByUserAsync(long userId, PermissionAssignDto permissionAssignDto, CancellationToken cancellationToken);
        Task<bool> AssignPermissionsByRoleAsync(long roleId, PermissionAssignDto permissionAssignDto, CancellationToken cancellationToken);
        Task<bool> RevokePermissionAsync(long roleId, long userId, long permissionId, CancellationToken cancellationToken = default);
    }
}
