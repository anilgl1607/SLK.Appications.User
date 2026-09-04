using Core.Data.Models;
using Core.Hosting.Interfaces;
using SLK.DataAccess.Repositories.Contracts;
using SLK.Dto.Interfaces;
using SLK.Models;
using SLK.Services.Operations.Contracts;
using System.Threading;
using System.Threading.Tasks;

namespace SLK.Services.Operations.Providers
{
    public class BranchReadOperations : IBranchReadOperations
    {
        private readonly IBranchQueryRepository _branchQueryRepository;
        private readonly IDtoMappers _dtoMappers;
        private readonly ICommonMapper _commonMapper;

        public BranchReadOperations(IBranchQueryRepository branchQueryRepository, IDtoMappers dtoMappers, ICommonMapper commonMapper)
        {
            _branchQueryRepository = branchQueryRepository;
            _dtoMappers = dtoMappers;
            _commonMapper = commonMapper;
        }

        public async Task<BranchModel?> GetBranchByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var branchDto = await _branchQueryRepository.GetBranchByIdAsync(id, cancellationToken);
            if (branchDto == null) return null;
            return _dtoMappers.ToModel(branchDto);
        }

        public async Task<PaginatedResultModel<SearchBranchResultModel>> SearchBranchesAsync(FilterRequestModel filterRequest, CancellationToken cancellationToken = default)
        {
            if (filterRequest.Pagination == null) filterRequest.Pagination = PaginationModel.Default;

            var filterDto = _commonMapper.ToDto(filterRequest);

            var paginatedResult = await _branchQueryRepository.SearchBranchesAsync(filterDto, cancellationToken);

            return _commonMapper.ToPaginatedResultModel(
                paginatedResult,
                dto => _dtoMappers.ToModel(dto)
            );
        }

        public async Task<System.Collections.Generic.IList<SearchBranchResultModel>> GetAllBranchesAsync(CancellationToken cancellationToken = default)
        {
            var dtos = await _branchQueryRepository.GetAllBranchesAsync(cancellationToken);
            return System.Linq.Enumerable.ToList(System.Linq.Enumerable.Select(dtos, d => _dtoMappers.ToModel(d)));
        }

        public async Task<System.Collections.Generic.IList<SearchBranchResultModel>> GetBranchesByUserIdAsync(long userId, CancellationToken cancellationToken = default)
        {
            var dtos = await _branchQueryRepository.GetBranchesByUserIdAsync(userId, cancellationToken);
            return System.Linq.Enumerable.ToList(System.Linq.Enumerable.Select(dtos, d => _dtoMappers.ToModel(d)));
        }
    }
}
