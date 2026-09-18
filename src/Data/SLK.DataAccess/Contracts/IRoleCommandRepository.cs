using System.Threading;
using System.Threading.Tasks;
using SLK.Dto;

namespace SLK.DataAccess.Contracts
{
    public interface IRoleCommandRepository
    {
        Task<RoleDto> AddRoleAsync(RoleDto roleDto, CancellationToken cancellationToken);
        Task<RoleDto> UpdateRoleAsync(RoleDto roleDto, CancellationToken cancellationToken);
        Task<bool> ChangeRoleStatusAsync(long roleId, int? status, CancellationToken cancellationToken);
    }
}
