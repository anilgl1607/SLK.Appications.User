using System.Threading;
using System.Threading.Tasks;
using SLK.Models;

namespace SLK.BServices.Contracts
{
    public interface ISystemConfigWriteOperations
    {
        Task<SystemConfigModel> AddSystemConfigAsync(SystemConfigModel systemConfigModel, CancellationToken cancellationToken);
        Task<SystemConfigModel> UpdateSystemConfigAsync(SystemConfigModel systemConfigModel, CancellationToken cancellationToken);
    }
}

