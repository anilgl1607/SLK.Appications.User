using System.Threading;
using System.Threading.Tasks;
using SLK.Models;

namespace SLK.BServices.Contracts
{
    public interface IPermissionsWriteOperations
    {
        Task<PermissionsModel> AddPermissionsAsync(PermissionsModel permissionsModel, CancellationToken cancellationToken);
        Task<PermissionsModel> UpdatePermissionsAsync(PermissionsModel permissionsModel, CancellationToken cancellationToken);
        Task<bool> PermissionStatusChangeAsync(long permissionId, int status, CancellationToken cancellationToken);
        Task<bool> AssignPermissionsAsync(PermissionsAssignModel permissionsAssignModel, CancellationToken cancellationToken);
        Task<bool> RevokePermissionAsync(RevokePermissionModel model, CancellationToken cancellationToken = default);
    }
}

