using Core.Data;
using Core.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SLK.DataAccess.MappingProfiles;
using SLK.DataAccess.Repositories.Contracts;
using SLK.Dto;
using SLK.EfCore;
using SLK.EfCore.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SLK.DataAccess.Repositories.Providers
{
    public class PermissionsQueryRepository : CommonContext<UserContext>, IPermissionsQueryRepository
    {
        private readonly IEntityMapper _entityMapper;

        public PermissionsQueryRepository(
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

        public async Task<IList<SidebarMenuDto>> GetSidebarMenuByRoleIdAsync(long roleId, CancellationToken cancellationToken = default)
        {
            IList<SidebarMenuDto> result = new List<SidebarMenuDto>();
            await UseReaderContextAsync(async ctx =>
            {
                var allowedPermissionIds = await ctx.RolePermissions
                    .AsNoTracking()
                    .Where(rp => rp.RoleId == roleId)
                    .Select(rp => rp.PermissionId)
                    .ToListAsync(cancellationToken);

                result = await BuildSidebarTreeAsync(ctx, allowedPermissionIds, cancellationToken);
            });
            return result;
        }

        public async Task<IList<SidebarMenuDto>> GetSidebarMenuByUserIdAsync(long userId, CancellationToken cancellationToken = default)
        {
            IList<SidebarMenuDto> result = new List<SidebarMenuDto>();
            await UseReaderContextAsync(async ctx =>
            {
                var allowedPermissionIds = await ctx.RolePermissions
                    .AsNoTracking()
                    .Where(rp => rp.UserId == userId)
                    .Select(rp => rp.PermissionId)
                    .ToListAsync(cancellationToken);

                result = await BuildSidebarTreeAsync(ctx, allowedPermissionIds, cancellationToken);
            });
            return result;
        }

        private async Task<IList<SidebarMenuDto>> BuildSidebarTreeAsync(UserContext ctx, List<long> allowedPermissionIds, CancellationToken cancellationToken)
        {
            if (allowedPermissionIds == null || allowedPermissionIds.Count == 0)
            {
                return new List<SidebarMenuDto>();
            }

            var rawPermissions = await ctx.Permissions
                .AsNoTracking()
                .Where(p => p.Status == 0 && allowedPermissionIds.Contains(p.Id))
                .OrderBy(p => p.Order)
                .ToListAsync(cancellationToken);

            return BuildSidebarTree(rawPermissions);
        }

        private IList<SidebarMenuDto> BuildSidebarTree(List<PermissionsEntity> rawPermissions)
        {
            if (rawPermissions == null || rawPermissions.Count == 0)
            {
                return new List<SidebarMenuDto>();
            }

            var flatPermissions = rawPermissions
                .Select(p => new SidebarMenuDto
                {
                    Id = p.Id,
                    ParentId = p.ParentId ?? 0,
                    Code = p.Code,
                    Name = p.Name,
                    Path = p.Path,
                    Icon = p.Icon,
                    Order = p.Order,
                    PermissionType = (SLK.Dto.PermissionTypes)(int)p.PermissionType
                })
                .ToList();

            var lookup = flatPermissions.ToLookup(p => p.ParentId);
            var tree = new List<SidebarMenuDto>();

            // Find roots (where ParentId is 0 or not found in the flat list)
            var rootNodes = flatPermissions.Where(p => p.ParentId == 0 || !flatPermissions.Any(f => f.Id == p.ParentId)).ToList();

            foreach (var root in rootNodes)
            {
                BuildTree(root, lookup);
                tree.Add(root);
            }

            return tree;
        }

        private void BuildTree(SidebarMenuDto node, ILookup<long, SidebarMenuDto> lookup)
        {
            node.Children = lookup[node.Id].OrderBy(c => c.Order).ToList();
            foreach (var child in node.Children)
            {
                BuildTree(child, lookup);
            }
        }

        public async Task<IList<SidebarMenuDto>> GetAllPermissionsAsync(CancellationToken cancellationToken = default)
        {
            IList<SidebarMenuDto> result = new List<SidebarMenuDto>();
            await UseReaderContextAsync(async ctx =>
            {
                var rawPermissions = await ctx.Permissions
                    .AsNoTracking()
                    .Where(p => p.Status == 0)
                    .OrderBy(p => p.Order)
                    .ToListAsync(cancellationToken);

                result = BuildSidebarTree(rawPermissions);
            });
            return result;
        }

        public async Task<PermissionsDto?> GetPermissionByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            PermissionsDto? result = null;
            await UseReaderContextAsync(async ctx =>
            {
                var permission = await ctx.Permissions.AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == id && p.Status == 0, cancellationToken);

                if (permission != null)
                {
                    result = _entityMapper.ToDto(permission);
                }
            });
            return result;
        }

        public async Task<IList<PermissionsDto>> GetPermissionsByTypeAsync(SLK.Dto.PermissionTypes type, CancellationToken cancellationToken = default)
        {
            var result = new List<PermissionsDto>();
            await UseReaderContextAsync(async ctx =>
            {
                var entityType = (SLK.EfCore.Entities.PermissionTypes)(int)type;
                var permissionsquery = (from p in ctx.Permissions
                                        where p.Status == 0 && p.PermissionType.Equals(entityType)
                                        orderby p.Order
                                        select p);
                var permissions = await permissionsquery.ToListAsync(cancellationToken);
                result = permissions.Select(p => _entityMapper.ToDto(p)).ToList();
            });
            return result;
        }
    }
}

