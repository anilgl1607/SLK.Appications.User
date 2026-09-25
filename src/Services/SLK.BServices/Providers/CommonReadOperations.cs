using System.Data.Entity.Migrations.Model;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Data.Dto;
using Core.Data.Models;
using Core.Hosting.Interfaces;
using SLK.BServices.Contracts;
using SLK.DataAccess.Contracts;
using SLK.Dto.Interfaces;
using SLK.Models;

namespace SLK.BServices.Providers
{
    public class CommonReadOperations : ICommonReadOperations
    {
        private readonly ICommonQueryRepository _queryRepository;
        private readonly IDtoMappers _dtoMappers;
        private readonly ICommonMapper _commonMapper;

        public CommonReadOperations(ICommonQueryRepository queryRepository, IDtoMappers dtoMappers, ICommonMapper commonMapper)
        {
            _queryRepository = queryRepository;
            _dtoMappers = dtoMappers;
            _commonMapper = commonMapper;
        }

        public async Task<CategoryModel?> GetCategoryByIdAsync(long id, CancellationToken cancellationToken)
        {
            var dto = await _queryRepository.GetCategoryByIdAsync(id, cancellationToken);
            return dto != null ? _dtoMappers.ToModel(dto) : null;
        }

        public async Task<PaginatedResultModel<CategoryModel>> SearchCategoriesAsync(FilterRequestModel request, CancellationToken cancellationToken)
        {
            if (request.Pagination == null) request.Pagination = PaginationModel.Default;
            var filterDto = _commonMapper.ToDto(request);

            var paginatedResult = await _queryRepository.SearchCategoriesAsync(filterDto, cancellationToken);
            return _commonMapper.ToPaginatedResultModel(paginatedResult, dto => _dtoMappers.ToModel(dto));
        }

        public async Task<CategoryItemModel?> GetCategoryItemByIdAsync(long id, CancellationToken cancellationToken)
        {
            var dto = await _queryRepository.GetCategoryItemByIdAsync(id, cancellationToken);
            return dto != null ? _dtoMappers.ToModel(dto) : null;
        }

        public async Task<PaginatedResultModel<CategoryItemModel>> SearchCategoryItemsAsync(FilterRequestModel request, CancellationToken cancellationToken)
        {
            if (request.Pagination == null) request.Pagination = PaginationModel.Default;
            var filterDto = _commonMapper.ToDto(request);

            var paginatedResult = await _queryRepository.SearchCategoryItemsAsync(filterDto, cancellationToken);
            return _commonMapper.ToPaginatedResultModel(paginatedResult, dto => _dtoMappers.ToModel(dto));
        }

        public async Task<ItemGroupModel?> GetItemGroupByIdAsync(long id, CancellationToken cancellationToken)
        {
            var dto = await _queryRepository.GetItemGroupByIdAsync(id, cancellationToken);
            return dto != null ? _dtoMappers.ToModel(dto) : null;
        }

        public async Task<PaginatedResultModel<ItemGroupModel>> SearchItemGroupsAsync(FilterRequestModel request, CancellationToken cancellationToken)
        {
            if (request.Pagination == null) request.Pagination = PaginationModel.Default;
            var filterDto = _commonMapper.ToDto(request);

            var paginatedResult = await _queryRepository.SearchItemGroupsAsync(filterDto, cancellationToken);
            return _commonMapper.ToPaginatedResultModel(paginatedResult, dto => _dtoMappers.ToModel(dto));
        }

        public async Task<ColumnsModel> GetColumnConfig(string code, CancellationToken cancellationToken)
        {
            var dto = await _queryRepository.ReadColumnsByCode(code, cancellationToken);
            return dto != null ? _dtoMappers.ToModel(dto) : new ColumnsModel { Code = code, Status = 0, ColumnJson = null };
        }
    }
}
