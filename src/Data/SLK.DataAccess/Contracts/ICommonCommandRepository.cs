using SLK.Dto;
using System.Threading;
using System.Threading.Tasks;

namespace SLK.DataAccess.Contracts
{
    public interface ICommonCommandRepository
    {
        Task<CategoryDto> AddCategoryAsync(CategoryDto dto, CancellationToken cancellationToken);
        Task<CategoryDto> UpdateCategoryAsync(CategoryDto dto, CancellationToken cancellationToken);
        Task<bool> ChangeCategoryStatusAsync(long id, int status, CancellationToken cancellationToken);

        Task<CategoryItemDto> AddCategoryItemAsync(CategoryItemDto dto, CancellationToken cancellationToken);
        Task<CategoryItemDto> UpdateCategoryItemAsync(CategoryItemDto dto, CancellationToken cancellationToken);
        Task<bool> ChangeCategoryItemStatusAsync(long id, int status, CancellationToken cancellationToken);

        Task<ItemGroupDto> AddItemGroupAsync(ItemGroupDto dto, CancellationToken cancellationToken);
        Task<ItemGroupDto> UpdateItemGroupAsync(ItemGroupDto dto, CancellationToken cancellationToken);
        Task<bool> ChangeItemGroupStatusAsync(long id, int status, CancellationToken cancellationToken);
    }
}
