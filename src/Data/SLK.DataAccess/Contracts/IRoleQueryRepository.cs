using System.Threading;
using System.Threading.Tasks;
using Core.Data.Dto;
using SLK.Dto;

namespace SLK.DataAccess.Repositories.Contracts
{
    public interface IRoleQueryRepository
    {
        Task<RoleDto?> GetRoleByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<PaginatedResultDto<SearchRoleResultDto>> SearchRolesAsync(FilterRequestDto requestDto, CancellationToken cancellationToken = default);
        Task<System.Collections.Generic.IList<RoleDto>> GetAllRolesAsync(CancellationToken cancellationToken = default);
    }
}

