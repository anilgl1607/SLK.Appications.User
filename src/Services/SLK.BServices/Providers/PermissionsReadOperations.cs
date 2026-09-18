using Core.Hosting.Interfaces;
using Microsoft.Extensions.Logging;
using SLK.BServices.Contracts;
using SLK.DataAccess.Repositories.Contracts;
using SLK.Dto.Interfaces;
using SLK.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SLK.Services.Operations.Providers
{
    public class PermissionsReadOperations : IPermissionsReadOperations
    {
        private readonly IPermissionsQueryRepository _permissionsQueryRepository;
        private readonly IDtoMappers _dtoMappers;
        private readonly ILogger<PermissionsReadOperations> _logger;

        public PermissionsReadOperations(
            IPermissionsQueryRepository permissionsQueryRepository,
            IDtoMappers dtoMappers,
            ILogger<PermissionsReadOperations> logger)
        {
            _permissionsQueryRepository = permissionsQueryRepository;
            _dtoMappers = dtoMappers;
            _logger = logger;
        }

        public async Task<IList<SidebarMenuModel>> GetSidebarMenuByRoleIdAsync(long roleId, CancellationToken cancellationToken = default)
        {
            var dtos = await _permissionsQueryRepository.GetSidebarMenuByRoleIdAsync(roleId, cancellationToken);
            return _dtoMappers.ToModelList(dtos);
        }

        public async Task<IList<SidebarMenuModel>> GetSidebarMenuByUserIdAsync(long userId, CancellationToken cancellationToken = default)
        {
            var dtos = await _permissionsQueryRepository.GetSidebarMenuByUserIdAsync(userId, cancellationToken);
            return _dtoMappers.ToModelList(dtos);
        }

        public async Task<IList<PermissionsModel>> GetAllPermissionsAsync(CancellationToken cancellationToken = default)
        {
            var dtos = await _permissionsQueryRepository.GetAllPermissionsAsync(cancellationToken);
            return _dtoMappers.ToModelList(dtos);
        }

        public async Task<PermissionsModel?> GetPermissionByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var dto = await _permissionsQueryRepository.GetPermissionByIdAsync(id, cancellationToken);
            return dto != null ? _dtoMappers.ToModel(dto) : null;
        }

        public async Task<IList<PermissionsModel>> GetPermissionsByTypeAsync(PermissionTypes type, CancellationToken cancellationToken = default)
        {
            var dtoType = (SLK.Dto.PermissionTypes)(int)type;
            var dtos = await _permissionsQueryRepository.GetPermissionsByTypeAsync(dtoType, cancellationToken);
            return _dtoMappers.ToModelList(dtos);
        }
    }
}

