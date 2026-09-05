using System.Threading;
using System.Threading.Tasks;
using Core.Data.Dto;
using SLK.Dto;

namespace SLK.DataAccess.Repositories.Contracts
{
    public interface IBranchQueryRepository
    {
        Task<BranchDto?> GetBranchByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<PaginatedResultDto<SearchBranchResultDto>> SearchBranchesAsync(FilterRequestDto requestDto, CancellationToken cancellationToken = default);
        Task<System.Collections.Generic.IList<BranchDto>> GetAllBranchesAsync(CancellationToken cancellationToken = default);
        Task<System.Collections.Generic.IList<BranchDto>> GetBranchesByUserIdAsync(long userId, CancellationToken cancellationToken = default);
    }
}
