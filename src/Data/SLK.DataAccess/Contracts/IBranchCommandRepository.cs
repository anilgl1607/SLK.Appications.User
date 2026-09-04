using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SLK.Dto;

namespace SLK.DataAccess.Contracts
{
    public interface IBranchCommandRepository
    {
        Task<BranchDto> AddBranchAsync(BranchDto branchDto, CancellationToken cancellationToken);
        Task<BranchDto> UpdateBranchAsync(BranchDto branchDto, CancellationToken cancellationToken);
        Task<bool> DeleteBranchAsync(long branchId, CancellationToken cancellationToken);
        Task<BranchAssignDto> AssignBranch(long userId, BranchAssignDto assignDto, CancellationToken cancellationToken);
    }
}
