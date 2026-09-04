using System.Threading;
using System.Threading.Tasks;
using Core.Data.Models;
using SLK.Models;

namespace SLK.Services.Operations.Contracts
{
    public interface IBranchReadOperations
    {
        Task<BranchModel?> GetBranchByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<PaginatedResultModel<SearchBranchResultModel>> SearchBranchesAsync(FilterRequestModel filterRequest, CancellationToken cancellationToken = default);
        Task<System.Collections.Generic.IList<SearchBranchResultModel>> GetAllBranchesAsync(CancellationToken cancellationToken = default);
        Task<System.Collections.Generic.IList<SearchBranchResultModel>> GetBranchesByUserIdAsync(long userId, CancellationToken cancellationToken = default);
    }
}
