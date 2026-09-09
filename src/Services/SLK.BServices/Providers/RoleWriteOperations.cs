using SLK.BServices.Contracts;
using SLK.DataAccess.Contracts;
using SLK.Dto.Interfaces;
using SLK.Models;

namespace SLK.BServices.Providers
{
    public class RoleWriteOperations : IRoleWriteOperations
    {
        private readonly IRoleCommandRepository _roleCommandRepository;
        private readonly IDtoMappers _dtoMappers;

        public RoleWriteOperations(
            IRoleCommandRepository roleCommandRepository,
            IDtoMappers dtoMappers)
        {
            _roleCommandRepository = roleCommandRepository;
            _dtoMappers = dtoMappers;
        }

        public async Task<RoleModel> AddRoleAsync(RoleModel roleModel, CancellationToken cancellationToken)
        {
            if (roleModel == null)
            {
                return new RoleModel
                {
                    ErrorCode = 400,
                    ErrorMessage = "Role request can not null."
                };
            }

            try
            {
                var dto = _dtoMappers.ToDto(roleModel);
                var resultDto = await _roleCommandRepository.AddRoleAsync(dto, cancellationToken);
                return _dtoMappers.ToModel(resultDto);
            }
            catch (InvalidOperationException ex)
            {
                roleModel.ErrorCode = 400;
                roleModel.ErrorMessage = ex.Message;
                return roleModel;
            }
        }

        public async Task<RoleModel> UpdateRoleAsync(RoleModel roleModel, CancellationToken cancellationToken)
        {
            if (roleModel == null)
            {
                return new RoleModel
                {
                    ErrorCode = 400,
                    ErrorMessage = "Role request can not null."
                };
            }

            try
            {
                var dto = _dtoMappers.ToDto(roleModel);
                var resultDto = await _roleCommandRepository.UpdateRoleAsync(dto, cancellationToken);
                return resultDto != null ? _dtoMappers.ToModel(resultDto) : null!;
            }
            catch (InvalidOperationException ex)
            {
                roleModel.ErrorCode = 400;
                roleModel.ErrorMessage = ex.Message;
                return roleModel;
            }
        }

        public async Task<bool> ChangeRoleStatusAsync(long roleId, int? status, CancellationToken cancellationToken)
        {
            return await _roleCommandRepository.ChangeRoleStatusAsync(roleId, status, cancellationToken);
        }

    }
}
