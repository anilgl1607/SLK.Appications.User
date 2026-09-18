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
                return new BranchModel
                {
                    ErrorCode = 400,
                    ErrorMessage = "Branch request Can not be null."
                };
            }

            try
            {
                var dto = _dtoMappers.ToDto(branchModel);
                var resultDto = await _branchCommandRepository.AddBranchAsync(dto, cancellationToken);
                return _dtoMappers.ToModel(resultDto);
            }
            catch (InvalidOperationException ex)
            {
                branchModel.ErrorCode = 400;
                branchModel.ErrorMessage = ex.Message;
                return branchModel;
            }
        }

        public async Task<BranchModel> UpdateBranchAsync(BranchModel branchModel, CancellationToken cancellationToken)
        {
            if (branchModel == null)
            {
                return new BranchModel
                {
                    ErrorCode = 400,
                    ErrorMessage = "Branch request Can not be null."
                };
            }

            try
            {
                var dto = _dtoMappers.ToDto(branchModel);
                var resultDto = await _branchCommandRepository.UpdateBranchAsync(dto, cancellationToken);
                return resultDto != null ? _dtoMappers.ToModel(resultDto) : null!;
            }
            catch (InvalidOperationException ex)
            {
                branchModel.ErrorCode = 400;
                branchModel.ErrorMessage = ex.Message;
                return branchModel;
            }
        }

        public async Task<bool> ChangeBranchStatusAsync(long branchId, int? status, CancellationToken cancellationToken)
        {
            return await _branchCommandRepository.ChangeBranchStatusAsync(branchId, status, cancellationToken);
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

            var resultdto = await _branchCommandRepository.AssignBranch(userId, dto, cancellationToken);

            return _dtoMappers.ToModel(resultdto);
        }
    }
}
