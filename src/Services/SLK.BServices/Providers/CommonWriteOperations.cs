using System;
using System.Threading;
using System.Threading.Tasks;
using SLK.BServices.Contracts;
using SLK.DataAccess.Contracts;
using SLK.Dto.Interfaces;
using SLK.Models;

namespace SLK.BServices.Providers
{
    public class CommonWriteOperations : ICommonWriteOperations
    {
        private readonly ICommonCommandRepository _commandRepository;
        private readonly IDtoMappers _dtoMappers;

        public CommonWriteOperations(ICommonCommandRepository commandRepository, IDtoMappers dtoMappers)
        {
            _commandRepository = commandRepository;
            _dtoMappers = dtoMappers;
        }

        public async Task<CategoryModel> AddCategoryAsync(CategoryModel model, CancellationToken cancellationToken)
        {
            var dto = _dtoMappers.ToDto(model);
            var result = await _commandRepository.AddCategoryAsync(dto, cancellationToken);
            return _dtoMappers.ToModel(result);
        }

        public async Task<CategoryModel> UpdateCategoryAsync(CategoryModel model, CancellationToken cancellationToken)
        {
            var dto = _dtoMappers.ToDto(model);
            var result = await _commandRepository.UpdateCategoryAsync(dto, cancellationToken);
            return _dtoMappers.ToModel(result);
        }

        public async Task<bool> ChangeCategoryStatusAsync(long id, int status, CancellationToken cancellationToken)
        {
            return await _commandRepository.ChangeCategoryStatusAsync(id, status, cancellationToken);
        }

        public async Task<CategoryItemModel> AddCategoryItemAsync(CategoryItemModel model, CancellationToken cancellationToken)
        {
            var dto = _dtoMappers.ToDto(model);
            var result = await _commandRepository.AddCategoryItemAsync(dto, cancellationToken);
            return _dtoMappers.ToModel(result);
        }

        public async Task<CategoryItemModel> UpdateCategoryItemAsync(CategoryItemModel model, CancellationToken cancellationToken)
        {
            var dto = _dtoMappers.ToDto(model);
            var result = await _commandRepository.UpdateCategoryItemAsync(dto, cancellationToken);
            return _dtoMappers.ToModel(result);
        }

        public async Task<bool> ChangeCategoryItemStatusAsync(long id, int status, CancellationToken cancellationToken)
        {
            return await _commandRepository.ChangeCategoryItemStatusAsync(id, status, cancellationToken);
        }

        public async Task<ItemGroupModel> AddItemGroupAsync(ItemGroupModel model, CancellationToken cancellationToken)
        {
            var dto = _dtoMappers.ToDto(model);
            var result = await _commandRepository.AddItemGroupAsync(dto, cancellationToken);
            return _dtoMappers.ToModel(result);
        }

        public async Task<ItemGroupModel> UpdateItemGroupAsync(ItemGroupModel model, CancellationToken cancellationToken)
        {
            var dto = _dtoMappers.ToDto(model);
            var result = await _commandRepository.UpdateItemGroupAsync(dto, cancellationToken);
            return _dtoMappers.ToModel(result);
        }

        public async Task<bool> ChangeItemGroupStatusAsync(long id, int status, CancellationToken cancellationToken)
        {
            return await _commandRepository.ChangeItemGroupStatusAsync(id, status, cancellationToken);
        }
    }
}
