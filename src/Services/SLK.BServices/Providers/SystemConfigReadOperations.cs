using SLK.DataAccess.Repositories.Contracts;
using SLK.Dto.Interfaces;
using SLK.Models;
using SLK.Services.Operations.Contracts;
using System.Threading;
using System.Threading.Tasks;

namespace SLK.Services.Operations.Providers
{
    public class SystemConfigReadOperations : ISystemConfigReadOperations
    {
        private readonly ISystemConfigQueryRepository _systemConfigQueryRepository;
        private readonly IDtoMappers _dtoMappers;

        public SystemConfigReadOperations(ISystemConfigQueryRepository systemConfigQueryRepository, IDtoMappers dtoMappers)
        {
            _systemConfigQueryRepository = systemConfigQueryRepository;
            _dtoMappers = dtoMappers;
        }

        public async Task<SystemConfigModel?> GetSystemConfigAsync(CancellationToken cancellationToken = default)
        {
            var dto = await _systemConfigQueryRepository.GetSystemConfigAsync(cancellationToken);
            if (dto == null) return null;
            return _dtoMappers.ToModel(dto);
        }

        public async Task<SystemConfigModel?> GetSystemConfigByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var dto = await _systemConfigQueryRepository.GetSystemConfigByIdAsync(id, cancellationToken);
            if (dto == null) return null;
            return _dtoMappers.ToModel(dto);
        }
    }
}

