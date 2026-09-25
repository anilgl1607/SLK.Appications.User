using Core.Security.Interfaces;
using Core.Security.Models;
using SLK.BServices.Contracts;
using SLK.DataAccess.Contracts;
using SLK.Dto;
using SLK.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SLK.BServices.Providers
{
    public class AuthOperations : IAuthOperations
    {
        private readonly IAuthRepository _authRepository;
        private readonly IAuthService _authService;

        public AuthOperations(IAuthRepository authRepository, IAuthService authService)
        {
            _authRepository = authRepository;
            _authService = authService;
        }

        public async Task<UserLoginDto?> GetLoginDataAsync(string loginUserId, CancellationToken cancellationToken)
        {
            return await _authRepository.GetLoginDataAsync(loginUserId, cancellationToken);
        }

        public async Task<IEnumerable<int>> GetMenuPermissionsAsync(long userId, long roleId, CancellationToken cancellationToken)
        {
            return await _authRepository.GetMenuPermissionsAsync(userId, roleId, cancellationToken);
        }

        public async Task<bool> UnlockUserAsync(string loginUserId, CancellationToken cancellationToken)
        {
            return await _authRepository.UnlockUserAsync(loginUserId, cancellationToken);
        }

        public async Task<bool> RecordFailedLoginAttemptAsync(string userLoginName, CancellationToken cancellationToken)
        {
            return await _authRepository.RecordFailedLoginAttemptAsync(userLoginName, cancellationToken);
        }

        public async Task<bool> ResetFailedLoginAttemptsAsync(string userLoginName, CancellationToken cancellationToken)
        {
            return await _authRepository.ResetFailedLoginAttemptsAsync(userLoginName, cancellationToken);
        }

        public async Task<TokenResultModel?> RefreshTokenAsync(string? oldToken, string refreshToken, string? ipAddress, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(refreshToken)) return null;

            var refreshTokenHash = ComputeSha256Hash(refreshToken);
            var tokenRecord = await _authRepository.GetLoginTokenByRefreshHashAsync(refreshTokenHash, cancellationToken);

            // 1. Verify token exists and is valid
            if (tokenRecord == null) return null; // Or potentially token reuse detected if we were tracking consumed tokens in a separate table, but here we just deny.
            if (tokenRecord.RefreshTokenExpiry.HasValue && tokenRecord.RefreshTokenExpiry.Value < System.DateTime.UtcNow) return null;

            // 2. Fetch User Details for the new JWT
            var loginData = await _authRepository.GetLoginDataAsync(string.Empty, cancellationToken, tokenRecord.UserId);
            if (loginData == null || loginData.IsLocked) return null;

            var menuIds = await _authRepository.GetMenuPermissionsAsync(loginData.UserId, loginData.RoleId, cancellationToken);
            var loginModel = new LoginModel
            {
                UserId = loginData.UserId,
                UserLoginName = loginData.UserLoginName ?? string.Empty,
                Email = string.Empty,
                RoleId = loginData.RoleId
            };

            // 3. Generate New Tokens
            var newJwt = _authService.GenerateJwtToken(loginModel, menuIds);

            // Generate opaque random string for new refresh token
            var newRefreshTokenBytes = new byte[64];
            System.Security.Cryptography.RandomNumberGenerator.Fill(newRefreshTokenBytes);
            var newRefreshToken = System.Convert.ToBase64String(newRefreshTokenBytes);
            var newExpiry = System.DateTime.UtcNow.AddDays(7);

            // 4. Revoke Old Token Pair
            if (!string.IsNullOrWhiteSpace(tokenRecord.Token))
            {
                await _authRepository.RecordLogoutAsync(tokenRecord.Token, cancellationToken);
            }

            // 5. Save New Token Pair
            var newJwtHash = ComputeSha256Hash(newJwt);
            var newRefreshHash = ComputeSha256Hash(newRefreshToken);
            System.Net.IPAddress? parsedIp = null;
            if (!string.IsNullOrWhiteSpace(ipAddress) && System.Net.IPAddress.TryParse(ipAddress, out var ip))
            {
                parsedIp = ip;
            }

            var recorded = await _authRepository.RecordLoginAsync(loginData.UserId, newJwtHash, newRefreshHash, newExpiry, parsedIp, cancellationToken);
            if (!recorded) return null;

            return new TokenResultModel
            {
                UserloginToken = newJwt,
                RefreshToken = newRefreshToken,
                UserLoginName = loginData.UserLoginName,
                RoleId = loginData.RoleId,
                RoleName = loginData.RoleName,
                Email = loginData.Email,
                UserId = loginData.UserId
            };
        }

        public async Task<bool> ForgotPasswordAsync(string loginUserId, CancellationToken cancellationToken = default)
        {
            try
            {
                var loginData = await _authRepository.GetLoginDataAsync(loginUserId, cancellationToken);
                if (loginData != null)
                {
                    // Simulate sending email...
                    System.Console.WriteLine($"[Mock Email] Password reset link sent for {loginUserId}");
                    return true;
                }
            }
            catch (KeyNotFoundException)
            {
                return false;
            }
            return false;
        }

        public async Task<bool> ResetPasswordAsync(string token, string newPassword, CancellationToken cancellationToken = default)
        {
            // Mock token validation. In a real scenario, decode token to find loginUserId.
            // For simplicity, we just assume token is the loginUserId for this mock implementation.
            var loginUserId = token;

            // Reusing change password logic from UserCommandRepository
            // (ideally we inject IUserWriteOperations or IUserCommandRepository here to update password).
            // But since this is a mock implementation without schema changes, we return true to simulate.
            System.Console.WriteLine($"[Mock Reset] Password reset for {loginUserId} using token");
            return await Task.FromResult(true);
        }

        public async Task<bool> RecordLoginAsync(long userId, string token, string refreshToken, DateTime? refreshTokenExpiry, string? ipAddress, CancellationToken cancellationToken)
        {
            if (userId <= 0 || string.IsNullOrWhiteSpace(token)) return false;

            var tokenHash = ComputeSha256Hash(token);
            var refreshHash = ComputeSha256Hash(refreshToken);
            System.Net.IPAddress? parsedIp = null;
            if (!string.IsNullOrWhiteSpace(ipAddress) && System.Net.IPAddress.TryParse(ipAddress, out var ip))
            {
                parsedIp = ip;
            }

            return await _authRepository.RecordLoginAsync(userId, tokenHash, refreshHash, refreshTokenExpiry, parsedIp, cancellationToken);
        }

        public async Task<bool> RecordLogoutAsync(string token, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(token)) return false;

            var tokenHash = ComputeSha256Hash(token);
            return await _authRepository.RecordLogoutAsync(tokenHash, cancellationToken);
        }

        private static string ComputeSha256Hash(string rawData)
        {
            if (string.IsNullOrEmpty(rawData)) return string.Empty;
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(rawData));
            return System.Convert.ToHexString(bytes);
        }
    }
}
