using System.Threading;
using System.Threading.Tasks;
using SLK.BServices.Contracts;
using SLK.DataAccess.Contracts;
using SLK.Dto.Interfaces;
using SLK.Models;

namespace SLK.BServices.Providers
{
    public class BranchWriteOperations : IBranchWriteOperations
    {
        private readonly IBranchCommandRepository _branchCommandRepository;
        private readonly IDtoMappers _dtoMappers;

        public BranchWriteOperations(
            IBranchCommandRepository branchCommandRepository, 
            IDtoMappers dtoMappers)
        {
            _branchCommandRepository = branchCommandRepository;
            _dtoMappers = dtoMappers;
        }

        public async Task<BranchModel> AddBranchAsync(BranchModel branchModel, CancellationToken cancellationToken)
        {
            if (branchModel == null)
            {
                branchModel?.ErrorCode=400;
                branchModel?.ErrorMessage="Branch request Can not be null.";
                return branchModel!;
            }
            var dto = _dtoMappers.ToDto(branchModel);
            var resultDto = await _branchCommandRepository.AddBranchAsync(dto, cancellationToken);
            return _dtoMappers.ToModel(resultDto);
        }

        public async Task<BranchModel> UpdateBranchAsync(BranchModel branchModel, CancellationToken cancellationToken)
        {
            if (branchModel == null)
            {
                branchModel?.ErrorCode=400;
                branchModel?.ErrorMessage="Branch request Can not be null.";
                return branchModel!;
            }
            
            var dto = _dtoMappers.ToDto(branchModel);
            var resultDto = await _branchCommandRepository.UpdateBranchAsync(dto, cancellationToken);
            return resultDto != null ? _dtoMappers.ToModel(resultDto) : null!;
        }

        public async Task<bool> DeleteBranchAsync(long branchId, CancellationToken cancellationToken)
        {
            return await _branchCommandRepository.DeleteBranchAsync(branchId, cancellationToken);
        }

        public async Task<BranchAssignInfo> AssignBranch(long userId, BranchAssignInfo branchAssignInfo, CancellationToken cancellationToken)
        {
            if (!branchAssignInfo.Branches.Any())
            {
                branchAssignInfo.ErrorMessage = "Atleast 1 Assigning Branch required.";
                branchAssignInfo.ErrorCode = 400; 
                return branchAssignInfo;
            }

            var dto = _dtoMappers.ToDto(branchAssignInfo);

            var resultdto=await _branchCommandRepository.AssignBranch(userId, dto, cancellationToken);

            return _dtoMappers.ToModel(resultdto);
        }
    }
}
