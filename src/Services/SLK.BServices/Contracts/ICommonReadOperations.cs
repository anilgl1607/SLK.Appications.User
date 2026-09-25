using SLK.Models;
using Core.Data.Models;
using System.Threading;
using System.Threading.Tasks;
using System.Data.Entity.Migrations.Model;

namespace SLK.BServices.Contracts
{
    public interface ICommonReadOperations
    {
        Task<CategoryModel?> GetCategoryByIdAsync(long id, CancellationToken cancellationToken);
        Task<PaginatedResultModel<CategoryModel>> SearchCategoriesAsync(FilterRequestModel request, CancellationToken cancellationToken);

        Task<CategoryItemModel?> GetCategoryItemByIdAsync(long id, CancellationToken cancellationToken);
        Task<PaginatedResultModel<CategoryItemModel>> SearchCategoryItemsAsync(FilterRequestModel request, CancellationToken cancellationToken);

        Task<ItemGroupModel?> GetItemGroupByIdAsync(long id, CancellationToken cancellationToken);
        Task<PaginatedResultModel<ItemGroupModel>> SearchItemGroupsAsync(FilterRequestModel request, CancellationToken cancellationToken);
        Task<ColumnsModel> GetColumnConfig(string code, CancellationToken cancellationToken);
    }
}
