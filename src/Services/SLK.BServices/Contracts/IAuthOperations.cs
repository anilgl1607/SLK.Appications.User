using SLK.Dto;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SLK.BServices.Contracts
{
    public interface IAuthOperations
    {
        Task<UserLoginDto?> GetLoginDataAsync(string loginUserId, CancellationToken cancellationToken);
        Task<IEnumerable<int>> GetMenuPermissionsAsync(long userId, long roleId, CancellationToken cancellationToken);
        Task<bool> UnlockUserAsync(string loginUserId, CancellationToken cancellationToken);
        Task<bool> RecordFailedLoginAttemptAsync(string userLoginName, CancellationToken cancellationToken);
        Task<bool> ResetFailedLoginAttemptsAsync(string userLoginName, CancellationToken cancellationToken);
        Task<string?> RefreshTokenAsync(string oldToken, string refreshToken, CancellationToken cancellationToken = default);
        Task<bool> ForgotPasswordAsync(string loginUserId, CancellationToken cancellationToken = default);
        Task<bool> ResetPasswordAsync(string token, string newPassword, CancellationToken cancellationToken = default);
        Task<bool> RecordLoginAsync(long userId, string token, string? ipAddress, CancellationToken cancellationToken);
        Task<bool> RecordLogoutAsync(string token, CancellationToken cancellationToken);
    }
}
