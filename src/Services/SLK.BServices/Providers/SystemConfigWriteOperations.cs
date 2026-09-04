using System;
using System.Threading;
using System.Threading.Tasks;
using SLK.BServices.Contracts;
using SLK.DataAccess.Contracts;
using SLK.Dto.Interfaces;
using SLK.Models;

namespace SLK.BServices.Providers
{
    public class SystemConfigWriteOperations : ISystemConfigWriteOperations
    {
        private readonly ISystemConfigCommandRepository _systemConfigCommandRepository;
        private readonly IDtoMappers _dtoMappers;

        public SystemConfigWriteOperations(
            ISystemConfigCommandRepository systemConfigCommandRepository,
            IDtoMappers dtoMappers)
        {
            _systemConfigCommandRepository = systemConfigCommandRepository;
            _dtoMappers = dtoMappers;
        }

        public async Task<SystemConfigModel> AddSystemConfigAsync(SystemConfigModel systemConfigModel, CancellationToken cancellationToken)
        {
            if (systemConfigModel == null)
            {
                return new SystemConfigModel
                {
                    ErrorCode = 400,
                    ErrorMessage = "System configuration request cannot be null."
                };
            }

            var dto = _dtoMappers.ToDto(systemConfigModel);
            var resultDto = await _systemConfigCommandRepository.AddSystemConfigAsync(dto, cancellationToken);
            return _dtoMappers.ToModel(resultDto);
        }

        public async Task<SystemConfigModel> UpdateSystemConfigAsync(SystemConfigModel systemConfigModel, CancellationToken cancellationToken)
        {
            if (systemConfigModel == null)
            {
                return new SystemConfigModel
                {
                    ErrorCode = 400,
                    ErrorMessage = "System configuration request cannot be null."
                };
            }

            var dto = _dtoMappers.ToDto(systemConfigModel);
            var resultDto = await _systemConfigCommandRepository.UpdateSystemConfigAsync(dto, cancellationToken);
            return _dtoMappers.ToModel(resultDto);
        }
    }
}

