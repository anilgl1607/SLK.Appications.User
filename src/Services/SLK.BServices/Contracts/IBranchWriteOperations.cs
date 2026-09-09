using System.Threading;
using System.Threading.Tasks;
using SLK.Models;

namespace SLK.BServices.Contracts
{
    public interface IBranchWriteOperations
    {
        Task<BranchModel> AddBranchAsync(BranchModel branchModel, CancellationToken cancellationToken);
        Task<BranchModel> UpdateBranchAsync(BranchModel branchModel, CancellationToken cancellationToken);
        Task<bool> ChangeBranchStatusAsync(long branchId, int? status, CancellationToken cancellationToken);
        Task<BranchAssignInfo> AssignBranch(long userId, BranchAssignInfo branchAssignInfo, CancellationToken cancellationToken);
    }
}
