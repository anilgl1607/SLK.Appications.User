using SLK.BServices.Contracts;
using SLK.DataAccess.Contracts;
using SLK.Dto.Interfaces;
using SLK.Models;
using System.Threading;
using System.Threading.Tasks;

namespace SLK.BServices.Providers
{
    public class PermissionsWriteOperations : IPermissionsWriteOperations
    {
        private readonly IPermissionsCommandRepository _permissionsCommandRepository;
        private readonly IDtoMappers _dtoMappers;

        public PermissionsWriteOperations(
            IPermissionsCommandRepository permissionsCommandRepository,
            IDtoMappers dtoMappers)
        {
            _permissionsCommandRepository = permissionsCommandRepository;
            _dtoMappers = dtoMappers;
        }

        public async Task<PermissionsModel> AddPermissionsAsync(PermissionsModel permissionsModel, CancellationToken cancellationToken)
        {
            if (permissionsModel == null)
            {
                return null!;
            }
            var dto = _dtoMappers.ToDto(permissionsModel);
            var resultDto = await _permissionsCommandRepository.AddPermissionsAsync(dto, cancellationToken);
            return _dtoMappers.ToModel(resultDto);
        }

        public async Task<PermissionsModel> UpdatePermissionsAsync(PermissionsModel permissionsModel, CancellationToken cancellationToken)
        {
            if (permissionsModel == null)
            {
                return null!;
            }
            var dto = _dtoMappers.ToDto(permissionsModel);
            var resultDto = await _permissionsCommandRepository.UpdatePermissionsAsync(dto, cancellationToken);
            return resultDto != null ? _dtoMappers.ToModel(resultDto) : null!;
        }

        public async Task<bool> PermissionStatusChangeAsync(long permissionId, int status, CancellationToken cancellationToken)
        {
            return await _permissionsCommandRepository.PermissionStatusChangeAsync(permissionId, status, cancellationToken);
        }

        public async Task<bool> RevokePermissionAsync(RevokePermissionModel model, CancellationToken cancellationToken = default)
        {
            return await _permissionsCommandRepository.RevokePermissionAsync(model.RoleId, model.UserId, model.PermissionId, cancellationToken);
        }

        public async Task<bool> AssignPermissionsAsync(PermissionsAssignModel permissionsAssignModel, CancellationToken cancellationToken)
        {
            if (permissionsAssignModel == null)
            {
                return false;
            }
            var dto = _dtoMappers.ToDto(permissionsAssignModel);
            if (dto.UserId > 0)
            {
                return await _permissionsCommandRepository.AssignPermissionsByUserAsync(dto.UserId, dto, cancellationToken);
            }
            else if (dto.RoleId > 0)
            {
                return await _permissionsCommandRepository.AssignPermissionsByRoleAsync(dto.RoleId, dto, cancellationToken);
            }

            return false;
        }
    }
}
