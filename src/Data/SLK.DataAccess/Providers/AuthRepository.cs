using Core.Data;
using Core.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SLK.DataAccess.Contracts;
using SLK.DataAccess.MappingProfiles;
using SLK.Dto;
using SLK.EfCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SLK.DataAccess.Providers
{
    public class AuthRepository : CommonContext<UserContext>, IAuthRepository
    {
        private readonly IEntityMapper _entityMapper;

        public AuthRepository(
            IConnectionStringProvider connectionStringProvider,
            ILoggerFactory loggerFactory,
            IEntityMapper entityMapper) : base(connectionStringProvider, loggerFactory, "UserWriteOnly") // or UserReadOnly
        {
            _entityMapper = entityMapper;
        }

        protected override UserContext GetContext(string connectionString, ILoggerFactory loggerFactory)
        {
            return new UserContext(connectionString, loggerFactory);
        }

        public async Task<UserLoginDto?> GetLoginDataAsync(string loginUserId, CancellationToken cancellationToken)
        {
            UserLoginDto? loginDto = null;
            await UseWriterContextAsync(async ctx =>
            {
                var entity = await ctx.UserLogins
                    .FirstOrDefaultAsync(u => u.userLoginId == loginUserId, cancellationToken);

                if (entity != null)
                {
                    loginDto = _entityMapper.ToDto(entity);
                }
                else throw new KeyNotFoundException($"User not found with {loginUserId}.");
            }, true);
            return loginDto;
        }

        public async Task<IEnumerable<int>> GetMenuPermissionsAsync(long userId, long roleId, CancellationToken cancellationToken)
        {
            var menuIds = new List<int>();
            await UseWriterContextAsync(async ctx =>
            {
                var roleMenuIds = await ctx.RolePermissions
                    .Where(rp => (roleId > 0 && rp.RoleId == roleId) || (userId > 0 && rp.UserId == userId))
                    .Select(rp => (Int32)rp.PermissionId)
                    .ToListAsync(cancellationToken);

                menuIds = roleMenuIds.Distinct().ToList();
            }, true);
            return menuIds;
        }

        public async Task<bool> UnlockUserAsync(string loginUserId, CancellationToken cancellationToken)
        {
            bool success = false;
            await UseWriterContextAsync(async ctx =>
            {
                var entity = await ctx.UserLogins.FirstOrDefaultAsync(u => u.userLoginId == loginUserId, cancellationToken);
                if (entity != null)
                {
                    entity.IsLocked = false;
                    ctx.UserLogins.Update(entity);
                    await ctx.SaveChangesAsync(cancellationToken);
                    success = true;
                }
                else
                {
                    throw new KeyNotFoundException($"User not found with {loginUserId}.");
                }
            }, true);
            return success;
        }
    }
}
