using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Core.Data;
using Core.Data.Dto;
using Core.Data.Interfaces;
using Microsoft.Extensions.Logging;
using SLK.DataAccess.Contracts;
using SLK.DataAccess.MappingProfiles;
using SLK.Dto;
using SLK.EfCore;
using SLK.EfCore.Entities;

namespace SLK.DataAccess.Providers
{
    public class CommonQueryRepository : CommonContext<UserContext>, ICommonQueryRepository
    {
        private readonly IEntityMapper _entityMapper;

        public CommonQueryRepository(
            IConnectionStringProvider connectionStringProvider,
            ILoggerFactory loggerFactory,
            IEntityMapper entityMapper) : base(connectionStringProvider, loggerFactory, "UserReadOnly")
        {
            _entityMapper = entityMapper;
        }

        protected override UserContext GetContext(string connectionString, ILoggerFactory loggerFactory)
        {
            return new UserContext(connectionString, loggerFactory);
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(long id, CancellationToken cancellationToken)
        {
            CategoryDto? dto = null;
            await UseReaderContextAsync(async ctx =>
            {
                var entity = await ctx.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
                dto = entity != null ? _entityMapper.ToDto(entity) : null;
            });
            return dto;
        }

        public async Task<PaginatedResultDto<CategoryDto>> SearchCategoriesAsync(FilterRequestDto request, CancellationToken cancellationToken)
        {
            var result = new PaginatedResultDto<CategoryDto>();
            await UseReaderContextAsync(async ctx =>
            {
                var query = ctx.Categories.AsNoTracking();
                var totalRecords = await query.CountAsync(cancellationToken);
                var skip = request.Pagination?.Skip ?? 0;
                var take = request.Pagination?.Take ?? 10;
                var items = await query.Skip(skip).Take(take).ToListAsync(cancellationToken);

                result.TotalCount = totalRecords;
                result.Items = items.Select(x => _entityMapper.ToDto(x)).ToList();
            });
            return result;
        }

        public async Task<CategoryItemDto?> GetCategoryItemByIdAsync(long id, CancellationToken cancellationToken)
        {
            CategoryItemDto? dto = null;
            await UseReaderContextAsync(async ctx =>
            {
                var entity = await ctx.CategoryItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
                dto = entity != null ? _entityMapper.ToDto(entity) : null;
            });
            return dto;
        }

        public async Task<PaginatedResultDto<CategoryItemDto>> SearchCategoryItemsAsync(FilterRequestDto request, CancellationToken cancellationToken)
        {
            var result = new PaginatedResultDto<CategoryItemDto>();
            await UseReaderContextAsync(async ctx =>
            {
                var query = ctx.CategoryItems.AsNoTracking();
                var totalRecords = await query.CountAsync(cancellationToken);
                var skip = request.Pagination?.Skip ?? 0;
                var take = request.Pagination?.Take ?? 10;
                var items = await query.Skip(skip).Take(take).ToListAsync(cancellationToken);

                result.TotalCount = totalRecords;
                result.Items = items.Select(x => _entityMapper.ToDto(x)).ToList();
            });
            return result;
        }

        public async Task<ItemGroupDto?> GetItemGroupByIdAsync(long id, CancellationToken cancellationToken)
        {
            ItemGroupDto? dto = null;
            await UseReaderContextAsync(async ctx =>
            {
                var entity = await ctx.ItemGroups.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
                dto = entity != null ? _entityMapper.ToDto(entity) : null;
            });
            return dto;
        }

        public async Task<PaginatedResultDto<ItemGroupDto>> SearchItemGroupsAsync(FilterRequestDto request, CancellationToken cancellationToken)
        {
            var result = new PaginatedResultDto<ItemGroupDto>();
            await UseReaderContextAsync(async ctx =>
            {
                var query = ctx.ItemGroups.AsNoTracking();
                var totalRecords = await query.CountAsync(cancellationToken);
                var skip = request.Pagination?.Skip ?? 0;
                var take = request.Pagination?.Take ?? 10;
                var items = await query.Skip(skip).Take(take).ToListAsync(cancellationToken);

                result.TotalCount = totalRecords;
                result.Items = items.Select(x => _entityMapper.ToDto(x)).ToList();
            });
            return result;
        }

        public async Task<ColumnsDto> ReadColumnsByCode(string Code, CancellationToken cancellationToken)
        {
            var dto = new ColumnsDto();
            await UseReaderContextAsync(async ctx =>
            {
                var entity = await(from cl in ctx.ColumnConfigs.AsNoTracking()
                                   where cl.Code!=null && cl.Code.ToLower() == Code.ToLower()
                                   select new ColumnConfigEntity
                                   {
                                       Id = cl.Id,
                                       Code = cl.Code,
                                       Status = cl.Status,
                                       ColumnsJson = cl.ColumnsJson
                                   }
                                   ).FirstOrDefaultAsync(cancellationToken);
                if (entity != null)
                {
                    dto = _entityMapper.ToDto(entity);
                }
            });
            return dto;
        }
    }
}
