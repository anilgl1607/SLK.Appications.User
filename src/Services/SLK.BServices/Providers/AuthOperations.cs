using SLK.BServices.Contracts;
using SLK.DataAccess.Contracts;
using SLK.Dto;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SLK.BServices.Providers
{
    public class AuthOperations : IAuthOperations
    {
        private readonly IAuthRepository _authRepository;

        public AuthOperations(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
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

        public async Task<string?> RefreshTokenAsync(string oldToken, string refreshToken, CancellationToken cancellationToken = default)
        {
            // In a real scenario, you'd validate the old token and the refresh token against the database.
            // For now, we mock generating a new one if oldToken is provided.
            if (string.IsNullOrWhiteSpace(oldToken)) return null;
            return await Task.FromResult("mocked_new_jwt_token_for_" + refreshToken);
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

        public async Task<bool> RecordLoginAsync(long userId, string token, string? ipAddress, CancellationToken cancellationToken)
        {
            if (userId <= 0 || string.IsNullOrWhiteSpace(token)) return false;

            var tokenHash = ComputeSha256Hash(token);
            System.Net.IPAddress? parsedIp = null;
            if (!string.IsNullOrWhiteSpace(ipAddress) && System.Net.IPAddress.TryParse(ipAddress, out var ip))
            {
                parsedIp = ip;
            }

            return await _authRepository.RecordLoginAsync(userId, tokenHash, parsedIp, cancellationToken);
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
