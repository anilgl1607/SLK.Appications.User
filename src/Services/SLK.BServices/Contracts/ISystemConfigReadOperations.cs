using System.Threading;
using System.Threading.Tasks;
using SLK.Models;

namespace SLK.Services.Operations.Contracts
{
    public interface ISystemConfigReadOperations
    {
        Task<SystemConfigModel?> GetSystemConfigAsync(CancellationToken cancellationToken = default);
        Task<SystemConfigModel?> GetSystemConfigByIdAsync(long id, CancellationToken cancellationToken = default);
    }
}

