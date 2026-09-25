using SLK.Models;
using System.Threading;
using System.Threading.Tasks;

namespace SLK.BServices.Contracts
{
    public interface ICommonWriteOperations
    {
        Task<CategoryModel> AddCategoryAsync(CategoryModel model, CancellationToken cancellationToken);
        Task<CategoryModel> UpdateCategoryAsync(CategoryModel model, CancellationToken cancellationToken);
        Task<bool> ChangeCategoryStatusAsync(long id, int status, CancellationToken cancellationToken);

        Task<CategoryItemModel> AddCategoryItemAsync(CategoryItemModel model, CancellationToken cancellationToken);
        Task<CategoryItemModel> UpdateCategoryItemAsync(CategoryItemModel model, CancellationToken cancellationToken);
        Task<bool> ChangeCategoryItemStatusAsync(long id, int status, CancellationToken cancellationToken);

        Task<ItemGroupModel> AddItemGroupAsync(ItemGroupModel model, CancellationToken cancellationToken);
        Task<ItemGroupModel> UpdateItemGroupAsync(ItemGroupModel model, CancellationToken cancellationToken);
        Task<bool> ChangeItemGroupStatusAsync(long id, int status, CancellationToken cancellationToken);
    }
}
