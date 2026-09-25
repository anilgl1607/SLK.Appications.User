using SLK.Dto;
using Core.Data.Dto;
using System.Threading;
using System.Threading.Tasks;

namespace SLK.DataAccess.Contracts
{
    public interface ICommonQueryRepository
    {
        Task<CategoryDto?> GetCategoryByIdAsync(long id, CancellationToken cancellationToken);
        Task<PaginatedResultDto<CategoryDto>> SearchCategoriesAsync(FilterRequestDto request, CancellationToken cancellationToken);

        Task<CategoryItemDto?> GetCategoryItemByIdAsync(long id, CancellationToken cancellationToken);
        Task<PaginatedResultDto<CategoryItemDto>> SearchCategoryItemsAsync(FilterRequestDto request, CancellationToken cancellationToken);

        Task<ItemGroupDto?> GetItemGroupByIdAsync(long id, CancellationToken cancellationToken);
        Task<PaginatedResultDto<ItemGroupDto>> SearchItemGroupsAsync(FilterRequestDto request, CancellationToken cancellationToken);
        Task<ColumnsDto> ReadColumnsByCode(string Code, CancellationToken cancellationToken);
    }
}
