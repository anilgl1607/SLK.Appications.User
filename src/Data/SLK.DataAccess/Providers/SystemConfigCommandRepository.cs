using Core.Data;
using Core.Data.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SLK.DataAccess.Contracts;
using SLK.DataAccess.MappingProfiles;
using SLK.Dto;
using SLK.EfCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SLK.DataAccess.Providers
{
    public class SystemConfigCommandRepository : CommonContext<UserContext>, ISystemConfigCommandRepository
    {
        private readonly IEntityMapper _entityMapper;
        private readonly HttpContext _httpContext;

        public SystemConfigCommandRepository(
            IConnectionStringProvider connectionStringProvider,
            ILoggerFactory loggerFactory,
            IHttpContextAccessor httpContextAccessor,
            IEntityMapper entityMapper) : base(connectionStringProvider, loggerFactory, "UserWriteOnly")
        {
            _entityMapper = entityMapper;
            _httpContext = httpContextAccessor.HttpContext!;
        }

        protected override UserContext GetContext(string connectionString, ILoggerFactory loggerFactory)
        {
            return new UserContext(connectionString, loggerFactory);
        }

        public async Task<SystemConfigDto> AddSystemConfigAsync(SystemConfigDto systemConfigDto, CancellationToken cancellationToken)
        {
            await UseWriterContextAsync(async ctx =>
            {
                var entity = _entityMapper.ToEntity(systemConfigDto);

                await DbUtility.ApplyAuditInfo(entity, isNew: true, _httpContext);

                await ctx.SystemConfigs.AddAsync(entity, cancellationToken);
                await ctx.SaveChangesAsync(cancellationToken);

                systemConfigDto.Id = entity.Id;
            }, true);

            return systemConfigDto;
        }

        public async Task<SystemConfigDto> UpdateSystemConfigAsync(SystemConfigDto systemConfigDto, CancellationToken cancellationToken)
        {
            await UseWriterContextAsync(async ctx =>
            {
                var existing = await ctx.SystemConfigs.FirstOrDefaultAsync(c => c.Id == systemConfigDto.Id, cancellationToken);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"System configuration with ID {systemConfigDto.Id} was not found.");
                }

                existing.IdleLogoutMin = systemConfigDto.IdleLogoutMin;
                existing.MaxFailedLoginAttempts = systemConfigDto.MaxFailedLoginAttempts;
                existing.PasswordLength = systemConfigDto.PasswordLength;
                existing.Prefix1 = systemConfigDto.Prefix1;
                existing.Prefix2 = systemConfigDto.Prefix2;
                existing.Prefix3 = systemConfigDto.Prefix3;
                existing.Prefix4 = systemConfigDto.Prefix4;

                await DbUtility.ApplyAuditInfo(existing, false, _httpContext);

                ctx.SystemConfigs.Update(existing);
                await ctx.SaveChangesAsync(cancellationToken);
            }, true);

            return systemConfigDto;
        }
    }
}

