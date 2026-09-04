using Core.Data;
using Core.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SLK.DataAccess.MappingProfiles;
using SLK.DataAccess.Repositories.Contracts;
using SLK.Dto;
using SLK.EfCore;
using System.Threading;
using System.Threading.Tasks;

namespace SLK.DataAccess.Repositories.Providers
{
    public class SystemConfigQueryRepository : CommonContext<UserContext>, ISystemConfigQueryRepository
    {
        private readonly IEntityMapper _entityMapper;

        public SystemConfigQueryRepository(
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

        public async Task<SystemConfigDto?> GetSystemConfigAsync(CancellationToken cancellationToken = default)
        {
            SystemConfigDto? systemConfigDto = null;
            await UseReaderContextAsync(async ctx =>
            {
                var entity = await ctx.SystemConfigs.AsNoTracking()
                    .FirstOrDefaultAsync(cancellationToken);

                if (entity != null)
                {
                    systemConfigDto = _entityMapper.ToDto(entity);
                }
            });
            return systemConfigDto;
        }

        public async Task<SystemConfigDto?> GetSystemConfigByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            SystemConfigDto? systemConfigDto = null;
            await UseReaderContextAsync(async ctx =>
            {
                var entity = await ctx.SystemConfigs.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

                if (entity != null)
                {
                    systemConfigDto = _entityMapper.ToDto(entity);
                }
            });
            return systemConfigDto;
        }
    }
}

