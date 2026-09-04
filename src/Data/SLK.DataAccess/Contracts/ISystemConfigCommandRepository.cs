using System.Threading;
using System.Threading.Tasks;
using SLK.Dto;

namespace SLK.DataAccess.Contracts
{
    public interface ISystemConfigCommandRepository
    {
        Task<SystemConfigDto> AddSystemConfigAsync(SystemConfigDto systemConfigDto, CancellationToken cancellationToken);
        Task<SystemConfigDto> UpdateSystemConfigAsync(SystemConfigDto systemConfigDto, CancellationToken cancellationToken);
    }
}

