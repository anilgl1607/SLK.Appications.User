using Core.Data;
using Core.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SLK.DataAccess.Contracts;
using SLK.DataAccess.MappingProfiles;
using SLK.Dto;
using SLK.EfCore;
using SLK.EfCore.Entities;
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

        public async Task<UserLoginDto?> GetLoginDataAsync(string loginUserId, CancellationToken cancellationToken, long userId = 0)
        {
            UserLoginDto? loginDto = null;
            await UseWriterContextAsync(async ctx =>
            {
                loginDto = await (from ul in ctx.UserLogins.AsNoTracking()
                                  join u in ctx.Users.AsNoTracking() on ul.UserId equals u.Id
                                  join r in ctx.Roles.AsNoTracking() on ul.RoleId equals r.Id
                                  where ul.UserLoginName == loginUserId || (userId > 0 && ul.UserId == userId)
                                  select new UserLoginDto
                                  {
                                      Id = ul.Id,
                                      UserId = ul.UserId,
                                      UserLoginName = ul.UserLoginName,
                                      RoleId = ul.RoleId,
                                      RoleName = r.Name,
                                      PasswordHash = ul.PasswordHash,
                                      Email = u.Email,
                                      IsLocked = ul.IsLocked,
                                      PasswordExpiry = ul.PasswordExpiry,
                                      Status = ul.Status
                                  }).FirstOrDefaultAsync(cancellationToken);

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
                var entity = await ctx.UserLogins.FirstOrDefaultAsync(u => u.UserLoginName == loginUserId, cancellationToken);
                if (entity != null)
                {
                    entity.IsLocked = false;
                    entity.FailedLoginAttempts = 0;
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

        public async Task<bool> RecordFailedLoginAttemptAsync(string userLoginName, CancellationToken cancellationToken)
        {
            bool isLocked = false;
            await UseWriterContextAsync(async ctx =>
            {
                var entity = await ctx.UserLogins.FirstOrDefaultAsync(u => u.UserLoginName == userLoginName, cancellationToken);
                if (entity != null)
                {
                    var systemConfig = await ctx.SystemConfigs.AsNoTracking().FirstOrDefaultAsync(cancellationToken);
                    long maxAttempts = (systemConfig != null && systemConfig.MaxFailedLoginAttempts > 0)
                        ? systemConfig.MaxFailedLoginAttempts
                        : 5;

                    entity.FailedLoginAttempts++;

                    if (entity.FailedLoginAttempts >= maxAttempts)
                    {
                        entity.IsLocked = true;
                        isLocked = true;
                    }

                    ctx.UserLogins.Update(entity);
                    await ctx.SaveChangesAsync(cancellationToken);
                }
                else
                {
                    throw new KeyNotFoundException($"User not found with {userLoginName}.");
                }
            }, true);
            return isLocked;
        }

        public async Task<bool> ResetFailedLoginAttemptsAsync(string userLoginName, CancellationToken cancellationToken)
        {
            bool success = false;
            await UseWriterContextAsync(async ctx =>
            {
                var entity = await ctx.UserLogins.FirstOrDefaultAsync(u => u.UserLoginName == userLoginName, cancellationToken);
                if (entity != null)
                {
                    if (entity.FailedLoginAttempts > 0)
                    {
                        entity.FailedLoginAttempts = 0;
                        ctx.UserLogins.Update(entity);
                        await ctx.SaveChangesAsync(cancellationToken);
                    }
                    success = true;
                }
            }, true);
            return success;
        }

        public async Task<bool> RecordLoginAsync(long userId, string tokenHash, string refreshTokenHash, DateTime? refreshTokenExpiry, System.Net.IPAddress? ipAddress, CancellationToken cancellationToken)
        {
            bool success = false;
            await UseWriterContextAsync(async ctx =>
            {
                var now = DateTime.UtcNow;
                var entity = new LoginTokenEntity
                {
                    UserId = userId,
                    Token = tokenHash,
                    RefreshToken = refreshTokenHash,
                    RefreshTokenExpiry = refreshTokenExpiry,
                    IpAddress = ipAddress,
                    LoginDate = now,
                    LogoutDate = null,
                    CreatedBy = userId,
                    CreatedOn = now,
                    UpdatedBy = userId,
                    UpdatedOn = now
                };

                await ctx.LoginTokens.AddAsync(entity, cancellationToken);
                await ctx.SaveChangesAsync(cancellationToken);
                success = true;
            }, true);
            return success;
        }

        public async Task<LoginTokenDto?> GetLoginTokenByRefreshHashAsync(string refreshTokenHash, CancellationToken cancellationToken)
        {
            LoginTokenDto? result = null;
            await UseReaderContextAsync(async ctx =>
            {
                var entity = await ctx.LoginTokens
                    .AsNoTracking()
                    .Where(lt => lt.RefreshToken == refreshTokenHash && lt.LogoutDate == null)
                    .OrderByDescending(lt => lt.LoginDate)
                    .FirstOrDefaultAsync(cancellationToken);

                if (entity != null)
                {
                    result = new LoginTokenDto
                    {
                        Id = entity.Id,
                        UserId = entity.UserId,
                        Token = entity.Token,
                        RefreshToken = entity.RefreshToken,
                        RefreshTokenExpiry = entity.RefreshTokenExpiry,
                        IpAddress = entity.IpAddress?.ToString(),
                        LoginDate = entity.LoginDate,
                        LogoutDate = entity.LogoutDate
                    };
                }
            });
            return result;
        }

        public async Task<bool> RecordLogoutAsync(string tokenHash, CancellationToken cancellationToken)
        {
            bool success = false;
            await UseWriterContextAsync(async ctx =>
            {
                var entity = await ctx.LoginTokens
                    .Where(lt => lt.Token == tokenHash && lt.LogoutDate == null)
                    .OrderByDescending(lt => lt.LoginDate)
                    .FirstOrDefaultAsync(cancellationToken);

                if (entity != null)
                {
                    entity.LogoutDate = DateTime.UtcNow;
                    entity.UpdatedOn = DateTime.UtcNow;
                    ctx.LoginTokens.Update(entity);
                    await ctx.SaveChangesAsync(cancellationToken);
                    success = true;
                }
            }, true);
            return success;
        }
    }
}
