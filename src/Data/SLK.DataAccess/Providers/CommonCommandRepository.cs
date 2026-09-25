using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Core.Data;
using Core.Data.Interfaces;
using Microsoft.Extensions.Logging;
using SLK.DataAccess.Contracts;
using SLK.DataAccess.MappingProfiles;
using SLK.Dto;
using SLK.EfCore;

namespace SLK.DataAccess.Providers
{
    public class CommonCommandRepository : CommonContext<UserContext>, ICommonCommandRepository
    {
        private readonly IEntityMapper _entityMapper;

        public CommonCommandRepository(
            IConnectionStringProvider connectionStringProvider,
            ILoggerFactory loggerFactory,
            IEntityMapper entityMapper) : base(connectionStringProvider, loggerFactory, "UserWriteOnly")
        {
            _entityMapper = entityMapper;
        }

        protected override UserContext GetContext(string connectionString, ILoggerFactory loggerFactory)
        {
            return new UserContext(connectionString, loggerFactory);
        }

        public async Task<CategoryDto> AddCategoryAsync(CategoryDto dto, CancellationToken cancellationToken)
        {
            CategoryDto result = null!;
            await UseWriterContextAsync(async ctx =>
            {
                var entity = _entityMapper.ToEntity(dto);
                entity.CreatedOn = DateTime.UtcNow;

                await ctx.Categories.AddAsync(entity, cancellationToken);
                await ctx.SaveChangesAsync(cancellationToken);
                result = _entityMapper.ToDto(entity);
            });
            return result;
        }

        public async Task<CategoryDto> UpdateCategoryAsync(CategoryDto dto, CancellationToken cancellationToken)
        {
            CategoryDto result = null!;
            await UseWriterContextAsync(async ctx =>
            {
                var entity = await ctx.Categories.FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);
                if (entity == null) throw new Exception("Category not found");

                entity.Name = dto.Name;
                entity.Description = dto.Description;
                entity.Status = dto.Status;
                entity.UpdatedOn = DateTime.UtcNow;

                ctx.Categories.Update(entity);
                await ctx.SaveChangesAsync(cancellationToken);
                result = _entityMapper.ToDto(entity);
            });
            return result;
        }

        public async Task<bool> ChangeCategoryStatusAsync(long id, int status, CancellationToken cancellationToken)
        {
            bool success = false;
            await UseWriterContextAsync(async ctx =>
            {
                var entity = await ctx.Categories.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
                if (entity != null)
                {
                    entity.Status = status;
                    entity.UpdatedOn = DateTime.UtcNow;
                    ctx.Categories.Update(entity);
                    success = await ctx.SaveChangesAsync(cancellationToken) > 0;
                }
            });
            return success;
        }

        public async Task<CategoryItemDto> AddCategoryItemAsync(CategoryItemDto dto, CancellationToken cancellationToken)
        {
            CategoryItemDto result = null!;
            await UseWriterContextAsync(async ctx =>
            {
                var entity = _entityMapper.ToEntity(dto);
                entity.CreatedOn = DateTime.UtcNow;

                await ctx.CategoryItems.AddAsync(entity, cancellationToken);
                await ctx.SaveChangesAsync(cancellationToken);
                result = _entityMapper.ToDto(entity);
            });
            return result;
        }

        public async Task<CategoryItemDto> UpdateCategoryItemAsync(CategoryItemDto dto, CancellationToken cancellationToken)
        {
            CategoryItemDto result = null!;
            await UseWriterContextAsync(async ctx =>
            {
                var entity = await ctx.CategoryItems.FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);
                if (entity == null) throw new Exception("CategoryItem not found");

                entity.CategoryId = dto.CategoryId;
                entity.Name = dto.Name;
                entity.Description = dto.Description;
                entity.Status = dto.Status;
                entity.UpdatedOn = DateTime.UtcNow;

                ctx.CategoryItems.Update(entity);
                await ctx.SaveChangesAsync(cancellationToken);
                result = _entityMapper.ToDto(entity);
            });
            return result;
        }

        public async Task<bool> ChangeCategoryItemStatusAsync(long id, int status, CancellationToken cancellationToken)
        {
            bool success = false;
            await UseWriterContextAsync(async ctx =>
            {
                var entity = await ctx.CategoryItems.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
                if (entity != null)
                {
                    entity.Status = status;
                    entity.UpdatedOn = DateTime.UtcNow;
                    ctx.CategoryItems.Update(entity);
                    success = await ctx.SaveChangesAsync(cancellationToken) > 0;
                }
            });
            return success;
        }

        public async Task<ItemGroupDto> AddItemGroupAsync(ItemGroupDto dto, CancellationToken cancellationToken)
        {
            ItemGroupDto result = null!;
            await UseWriterContextAsync(async ctx =>
            {
                var entity = _entityMapper.ToEntity(dto);
                entity.CreatedOn = DateTime.UtcNow;

                await ctx.ItemGroups.AddAsync(entity, cancellationToken);
                await ctx.SaveChangesAsync(cancellationToken);
                result = _entityMapper.ToDto(entity);
            });
            return result;
        }

        public async Task<ItemGroupDto> UpdateItemGroupAsync(ItemGroupDto dto, CancellationToken cancellationToken)
        {
            ItemGroupDto result = null!;
            await UseWriterContextAsync(async ctx =>
            {
                var entity = await ctx.ItemGroups.FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);
                if (entity == null) throw new Exception("ItemGroup not found");

                entity.MainCategoryId = dto.MainCategoryId;
                entity.MainCategoryItemId = dto.MainCategoryItemId;
                entity.ChildCategoryId = dto.ChildCategoryId;
                entity.ChildCategoryItemId = dto.ChildCategoryItemId;
                entity.Status = dto.Status;
                entity.UpdatedOn = DateTime.UtcNow;

                ctx.ItemGroups.Update(entity);
                await ctx.SaveChangesAsync(cancellationToken);
                result = _entityMapper.ToDto(entity);
            });
            return result;
        }

        public async Task<bool> ChangeItemGroupStatusAsync(long id, int status, CancellationToken cancellationToken)
        {
            bool success = false;
            await UseWriterContextAsync(async ctx =>
            {
                var entity = await ctx.ItemGroups.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
                if (entity != null)
                {
                    entity.Status = status;
                    entity.UpdatedOn = DateTime.UtcNow;
                    ctx.ItemGroups.Update(entity);
                    success = await ctx.SaveChangesAsync(cancellationToken) > 0;
                }
            });
            return success;
        }
    }
}
