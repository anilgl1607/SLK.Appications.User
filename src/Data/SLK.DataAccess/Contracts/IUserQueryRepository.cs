using System.Threading;
using System.Threading.Tasks;
using Core.Data.Dto;
using SLK.Dto;
namespace SLK.DataAccess.Repositories.Contracts
{
    public interface IUserQueryRepository
    {
        Task<UserDto?> GetUserByIdAsync(long id, CancellationToken cancellationToken);
        Task<PaginatedResultDto<SearchUserResultDto>> SearchUsers(FilterRequestDto requestDto, CancellationToken cancellationToken);
        Task<System.Collections.Generic.IList<UserDto>> GetAllUsersAsync(CancellationToken cancellationToken);
        Task<PaginatedResultDto<SearchBranchUserResultDto>> SearchBranchUsersAsync(FilterRequestDto requestDto, CancellationToken cancellationToken = default);
    }
}
