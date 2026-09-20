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
    public class PermissionsCommandRepository : CommonContext<UserContext>, IPermissionsCommandRepository
    {
        private readonly IEntityMapper _entityMapper;
        private HttpContext _httpContext;

        public PermissionsCommandRepository(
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

        public async Task<PermissionsDto> AddPermissionsAsync(PermissionsDto permissionsDto, CancellationToken cancellationToken)
        {
            try
            {
                await UseWriterContextAsync(async (ctx) =>
                    {
                        var permissionsEntity = _entityMapper.ToEntity(permissionsDto);
                        permissionsEntity.Id = 0;
                        if (permissionsEntity.ParentId <= 0)
                        {
                            permissionsEntity.ParentId = null;
                        }

                        await DbUtility.ApplyAuditInfo(permissionsEntity, true, _httpContext);
                        await ctx.Permissions.AddAsync(permissionsEntity, cancellationToken);
                        await ctx.SaveChangesAsync(cancellationToken);

                        permissionsDto.Id = permissionsEntity.Id;
                    }, true);
                return permissionsDto;
            }
            catch (Exception e)
            {
                throw new InvalidOperationException("failed to save permissions", e);
            }
        }

        public async Task<PermissionsDto> UpdatePermissionsAsync(PermissionsDto permissionsDto, CancellationToken cancellationToken)
        {
            await UseWriterContextAsync(async (ctx) =>
            {
                var existingPermissions = await ctx.Permissions.FirstOrDefaultAsync(p => p.Id == permissionsDto.Id, cancellationToken);
                if (existingPermissions == null)
                {
                    throw new KeyNotFoundException($"Permission with ID {permissionsDto.Id} was not found.");
                }

                existingPermissions.ParentId = permissionsDto.ParentId > 0 ? permissionsDto.ParentId : null;
                existingPermissions.Code = permissionsDto.Code;
                existingPermissions.Name = permissionsDto.Name;
                existingPermissions.Description = permissionsDto.Description;
                existingPermissions.Path = permissionsDto.Path;
                existingPermissions.Icon = permissionsDto.Icon;
                existingPermissions.Order = permissionsDto.Order;
                existingPermissions.PermissionType = (SLK.EfCore.Entities.PermissionTypes)permissionsDto.PermissionType;
                existingPermissions.Status = permissionsDto.Status;

                await DbUtility.ApplyAuditInfo(existingPermissions, false, _httpContext);
                ctx.Permissions.Update(existingPermissions);
                await ctx.SaveChangesAsync(cancellationToken);
            }, true);
            return permissionsDto;
        }

        public async Task<bool> PermissionStatusChangeAsync(long permissionId, int status, CancellationToken cancellationToken)
        {
            bool result = false;
            await UseWriterContextAsync(async (ctx) =>
            {
                var permissionEntity = await ctx.Permissions.FirstOrDefaultAsync(p => p.Id == permissionId, cancellationToken);
                if (permissionEntity != null)
                {
                    permissionEntity.Status = status;

                    await DbUtility.ApplyAuditInfo(permissionEntity, false, _httpContext);

                    ctx.Permissions.Update(permissionEntity);
                    await ctx.SaveChangesAsync(cancellationToken);
                    result = true;
                }
            }, true);
            return result;
        }

        public async Task<bool> AssignPermissionsByUserAsync(long userId, PermissionAssignDto permissionAssignDto, CancellationToken cancellationToken)
        {
            bool result = false;
            await UseWriterContextAsync(async (ctx) =>
            {
                var existing = await ctx.RolePermissions
                    .Where(rp => rp.UserId == permissionAssignDto.UserId)
                    .ToListAsync(cancellationToken);

                if (existing.Count > 0)
                {
                    ctx.RolePermissions.RemoveRange(existing);
                    await ctx.SaveChangesAsync(cancellationToken);
                }

                if (permissionAssignDto.Permissions != null && permissionAssignDto.Permissions.Count > 0)
                {
                    var user = await ctx.UserLogins.AsNoTracking().FirstOrDefaultAsync(ul => ul.UserId == permissionAssignDto.UserId, cancellationToken);
                    var resolvedRoleId = permissionAssignDto.RoleId > 0 ? permissionAssignDto.RoleId : (user?.RoleId ?? 1);

                    var newEntities = _entityMapper.ToEntityList(permissionAssignDto.Permissions);
                    foreach (var entity in newEntities)
                    {
                        entity.Id = 0;
                        entity.UserId = permissionAssignDto.UserId;
                        entity.RoleId = resolvedRoleId;
                        await DbUtility.ApplyAuditInfo(entity, true, _httpContext);

                    }
                    await ctx.RolePermissions.AddRangeAsync(newEntities, cancellationToken);
                }

                await ctx.SaveChangesAsync(cancellationToken);
                result = true;
            }, true);
            return result;
        }
        public async Task<bool> AssignPermissionsByRoleAsync(long roleId, PermissionAssignDto permissionAssignDto, CancellationToken cancellationToken)
        {
            bool result = false;
            await UseWriterContextAsync(async (ctx) =>
            {
                var existing = await ctx.RolePermissions
                    .Where(rp => rp.RoleId == permissionAssignDto.RoleId)
                    .ToListAsync(cancellationToken);

                if (existing.Count > 0)
                {
                    ctx.RolePermissions.RemoveRange(existing);
                    await ctx.SaveChangesAsync(cancellationToken);
                }

                if (permissionAssignDto.Permissions != null && permissionAssignDto.Permissions.Count > 0)
                {
                    var targetUserIds = new List<long>();
                    if (permissionAssignDto.UserId > 0)
                    {
                        targetUserIds.Add(permissionAssignDto.UserId);
                    }
                    else
                    {
                        var usersInRole = await ctx.UserLogins
                            .Where(u => u.RoleId == permissionAssignDto.RoleId && u.Status == 0)
                            .Select(u => u.Id)
                            .ToListAsync(cancellationToken);

                        if (usersInRole.Count > 0)
                        {
                            targetUserIds.AddRange(usersInRole);
                        }
                        else
                        {
                            var firstUser = await ctx.Users.FirstOrDefaultAsync(cancellationToken);
                            if (firstUser != null)
                            {
                                targetUserIds.Add(firstUser.Id);
                            }
                        }
                    }

                    foreach (var targetUserId in targetUserIds)
                    {
                        var newEntities = _entityMapper.ToEntityList(permissionAssignDto.Permissions);
                        foreach (var entity in newEntities)
                        {
                            entity.Id = 0;
                            entity.RoleId = permissionAssignDto.RoleId;
                            entity.UserId = targetUserId;

                            await DbUtility.ApplyAuditInfo(entity, true, _httpContext);
                        }
                        await ctx.RolePermissions.AddRangeAsync(newEntities, cancellationToken);
                    }
                }

                await ctx.SaveChangesAsync(cancellationToken);
                result = true;
            }, true);
            return result;
        }

        public async Task<bool> RevokePermissionAsync(long roleId, long userId, long permissionId, CancellationToken cancellationToken = default)
        {
            bool isRevoked = false;
            await UseWriterContextAsync(async ctx =>
            {
                var rolePermission = await ctx.RolePermissions
                    .FirstOrDefaultAsync(rp => (roleId <= 0 || rp.RoleId == roleId) && (userId <= 0 || rp.UserId == userId) && rp.PermissionId == permissionId, cancellationToken);

                if (rolePermission != null)
                {
                    ctx.RolePermissions.Remove(rolePermission);
                    await ctx.SaveChangesAsync(cancellationToken);
                    isRevoked = true;
                }
            }, true);

            return isRevoked;
        }
    }
}
