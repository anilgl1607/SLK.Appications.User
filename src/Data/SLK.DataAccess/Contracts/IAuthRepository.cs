using SLK.Dto;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SLK.DataAccess.Contracts
{
    public interface IAuthRepository
    {
        Task<UserLoginDto?> GetLoginDataAsync(string loginUserId, CancellationToken cancellationToken, long userId = 0);
        Task<IEnumerable<int>> GetMenuPermissionsAsync(long userId, long roleId, CancellationToken cancellationToken);
        Task<bool> UnlockUserAsync(string loginUserId, CancellationToken cancellationToken);
        Task<bool> RecordFailedLoginAttemptAsync(string userLoginName, CancellationToken cancellationToken);
        Task<bool> ResetFailedLoginAttemptsAsync(string userLoginName, CancellationToken cancellationToken);
        Task<bool> RecordLoginAsync(long userId, string tokenHash, string refreshTokenHash, DateTime? refreshTokenExpiry, System.Net.IPAddress? ipAddress, CancellationToken cancellationToken);
        Task<LoginTokenDto?> GetLoginTokenByRefreshHashAsync(string refreshTokenHash, CancellationToken cancellationToken);
        Task<bool> RecordLogoutAsync(string tokenHash, CancellationToken cancellationToken);
    }
}
