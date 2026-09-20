using Core.Data;
using Core.Data.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SLK.DataAccess.Contracts;
using SLK.DataAccess.MappingProfiles;
using SLK.Dto;
using SLK.EfCore;
using SLK.EfCore.Entities;

namespace SLK.DataAccess.Providers
{
    public class RoleCommandRepository : CommonContext<UserContext>, IRoleCommandRepository
    {
        private readonly IEntityMapper _entityMapper;
        private readonly HttpContext _httpContext;
        public RoleCommandRepository(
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

        public async Task<RoleDto> AddRoleAsync(RoleDto roleDto, CancellationToken cancellationToken)
        {
            await UseWriterContextAsync(async (ctx) =>
            {
                var trimmedName = roleDto.Name?.Trim() ?? string.Empty;
                var trimmedCode = roleDto.Code?.Trim() ?? string.Empty;

                var conflictingRoles = await ctx.Roles.AsNoTracking()
                    .Where(r => r.Status == 0 &&
                        (r.Rank == roleDto.Rank ||
                         (!string.IsNullOrEmpty(trimmedName) && r.Name != null && r.Name.ToLower() == trimmedName.ToLower()) ||
                         (!string.IsNullOrEmpty(trimmedCode) && r.Code != null && r.Code.ToLower() == trimmedCode.ToLower())))
                    .ToListAsync(cancellationToken);

                if (conflictingRoles.Any(r => r.Rank == roleDto.Rank))
                {
                    throw new InvalidOperationException("Already role exists with same rank");
                }

                if (!string.IsNullOrEmpty(trimmedName) &&
                    conflictingRoles.Any(r => !string.IsNullOrEmpty(r.Name) && string.Equals(r.Name.Trim(), trimmedName, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new InvalidOperationException("Already role exists with same name");
                }

                if (!string.IsNullOrEmpty(trimmedCode) &&
                    conflictingRoles.Any(r => !string.IsNullOrEmpty(r.Code) && string.Equals(r.Code.Trim(), trimmedCode, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new InvalidOperationException("Already role exists with same code");
                }

                var roleEntity = _entityMapper.ToEntity(roleDto);

                await DbUtility.ApplyAuditInfo(roleEntity, true, _httpContext);

                await ctx.Roles.AddAsync(roleEntity, cancellationToken);
                await ctx.SaveChangesAsync(cancellationToken);

                roleDto.Id = roleEntity.Id;

            }, true);
            return roleDto;
        }

        public async Task<RoleDto> UpdateRoleAsync(RoleDto roleDto, CancellationToken cancellationToken)
        {
            await UseWriterContextAsync(async (ctx) =>
            {
                var existingRole = await ctx.Roles.FirstOrDefaultAsync(r => r.Id == roleDto.Id, cancellationToken);
                if (existingRole == null)
                {
                    throw new KeyNotFoundException($"Role with ID {roleDto.Id} was not found.");
                }

                var trimmedName = roleDto.Name?.Trim() ?? string.Empty;
                var trimmedCode = roleDto.Code?.Trim() ?? string.Empty;

                var conflictingRoles = await ctx.Roles.AsNoTracking()
                    .Where(r => r.Status == 0 && r.Id != roleDto.Id &&
                        (r.Rank == roleDto.Rank ||
                         (!string.IsNullOrEmpty(trimmedName) && r.Name != null && r.Name.ToLower() == trimmedName.ToLower()) ||
                         (!string.IsNullOrEmpty(trimmedCode) && r.Code != null && r.Code.ToLower() == trimmedCode.ToLower())))
                    .ToListAsync(cancellationToken);

                if (conflictingRoles.Any(r => r.Rank == roleDto.Rank))
                {
                    throw new InvalidOperationException("Already role exists with same rank");
                }

                if (!string.IsNullOrEmpty(trimmedName) &&
                    conflictingRoles.Any(r => !string.IsNullOrEmpty(r.Name) && string.Equals(r.Name.Trim(), trimmedName, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new InvalidOperationException("Already role exists with same name");
                }

                if (!string.IsNullOrEmpty(trimmedCode) &&
                    conflictingRoles.Any(r => !string.IsNullOrEmpty(r.Code) && string.Equals(r.Code.Trim(), trimmedCode, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new InvalidOperationException("Already role exists with same code");
                }

                existingRole.Code = roleDto.Code;
                existingRole.Name = roleDto.Name;
                existingRole.Description = roleDto.Description;
                existingRole.Rank = roleDto.Rank;
                existingRole.Status = roleDto.Status;

                await DbUtility.ApplyAuditInfo(existingRole, false, _httpContext);

                ctx.Roles.Update(existingRole);
                await ctx.SaveChangesAsync(cancellationToken);
            }, true);
            return roleDto;
        }

        public async Task<bool> ChangeRoleStatusAsync(long roleId, int? status, CancellationToken cancellationToken)
        {
            bool result = false;
            await UseWriterContextAsync(async (ctx) =>
            {
                var roleEntity = await ctx.Roles.FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);
                if (roleEntity != null)
                {
                    roleEntity.Status = status.HasValue ? status.Value : (roleEntity.Status == 0 ? 1 : 0);

                    await DbUtility.ApplyAuditInfo(roleEntity, false, _httpContext);

                    ctx.Roles.Update(roleEntity);
                    await ctx.SaveChangesAsync(cancellationToken);
                    result = true;
                }
                else
                {
                    throw new KeyNotFoundException($"Role not found with Id: {roleId}");
                }
            }, true);
            return result;
        }

    }
}
