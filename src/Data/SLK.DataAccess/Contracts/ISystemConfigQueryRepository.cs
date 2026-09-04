using System.Threading;
using System.Threading.Tasks;
using SLK.Dto;

namespace SLK.DataAccess.Repositories.Contracts
{
    public interface ISystemConfigQueryRepository
    {
        Task<SystemConfigDto?> GetSystemConfigAsync(CancellationToken cancellationToken = default);
        Task<SystemConfigDto?> GetSystemConfigByIdAsync(long id, CancellationToken cancellationToken = default);
    }
}

