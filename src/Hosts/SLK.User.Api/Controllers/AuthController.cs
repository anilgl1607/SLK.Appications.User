using Asp.Versioning;
using Core.Security.Interfaces;
using Core.Security.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SLK.BServices.Contracts;
using SLK.Models;

namespace SLK.User.Api.Controllers
{
    [Route("eapi-auth/v{version:apiVersion}")]
    [ApiVersion("1")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthOperations _authOperations;
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthOperations authOperations, IAuthService authService, ILogger<AuthController> logger)
        {
            _authOperations = authOperations;
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> LoginCheck([FromBody] AuthUserModel authUser, CancellationToken cancellationToken = default)
        {
            if (authUser == null || string.IsNullOrWhiteSpace(authUser.LoginUserName) || string.IsNullOrWhiteSpace(authUser.Password))
            {
                return BadRequest("Invalid login details.");
            }

            try
            {
                var loginData = await _authOperations.GetLoginDataAsync(authUser.LoginUserName, cancellationToken);

                if (loginData == null || string.IsNullOrWhiteSpace(loginData.PasswordHash))
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"User Not Found with {authUser.LoginUserName}.");
                }

                if (loginData.IsLocked)
                {
                    return StatusCode(StatusCodes.Status401Unauthorized, "Account is locked.");
                }

                if (!_authService.VerifyPassword(authUser.Password, loginData.PasswordHash))
                {
                    var isLocked = await _authOperations.RecordFailedLoginAttemptAsync(authUser.LoginUserName, cancellationToken);
                    if (isLocked)
                    {
                        return StatusCode(StatusCodes.Status401Unauthorized, "Account is locked due to multiple failed login attempts.");
                    }
                    return StatusCode(StatusCodes.Status401Unauthorized, "Invalid credentials.");
                }

                await _authOperations.ResetFailedLoginAttemptsAsync(authUser.LoginUserName, cancellationToken);

                var menuIds = await _authOperations.GetMenuPermissionsAsync(loginData.UserId, loginData.RoleId, cancellationToken);

                var loginModel = new LoginModel
                {
                    UserId = loginData.UserId,
                    UserLoginName = loginData.UserLoginName ?? string.Empty,
                    Email = string.Empty,
                    RoleId = loginData.RoleId
                };

                var token = _authService.GenerateJwtToken(loginModel, menuIds);

                // Generate opaque refresh token
                var refreshTokenBytes = new byte[64];
                System.Security.Cryptography.RandomNumberGenerator.Fill(refreshTokenBytes);
                var refreshToken = Convert.ToBase64String(refreshTokenBytes);
                var refreshTokenExpiry = DateTime.UtcNow.AddDays(7);

                var clientIp = GetClientIpAddress();
                await _authOperations.RecordLoginAsync(loginData.UserId, token, refreshToken, refreshTokenExpiry, clientIp, cancellationToken);

                // Set HttpOnly cookie for web clients
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax,
                    Expires = refreshTokenExpiry
                };
                Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);

                return StatusCode(StatusCodes.Status200OK, new TokenResultModel
                {
                    UserloginToken = token,
                    RefreshToken = refreshToken,
                    UserLoginName = loginData.UserLoginName,
                    RoleId = loginData.RoleId,
                    RoleName = loginData.RoleName,
                    Email = loginData.Email,
                    UserId = loginData.UserId
                });
            }
            catch (KeyNotFoundException e)
            {
                _logger.LogError(e, $"User not found with {authUser.LoginUserName}.");
                return StatusCode(StatusCodes.Status404NotFound, e.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during login verification.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPost("user/unlock/{loginUserId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UnlockUser(string loginUserId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(loginUserId))
            {
                return BadRequest("Invalid login details.");
            }

            try
            {
                var success = await _authOperations.UnlockUserAsync(loginUserId, cancellationToken);

                if (success)
                {
                    return StatusCode(StatusCodes.Status200OK, "User successfully unlocked.");
                }

                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to unlock user.");
            }
            catch (KeyNotFoundException e)
            {
                _logger.LogError(e, $"User not found with {loginUserId}.");
                return StatusCode(StatusCodes.Status404NotFound, e.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during user unlock.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPost("refresh-token")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenModel model, CancellationToken cancellationToken = default)
        {
            // Attempt to get token from HttpOnly cookie first, fallback to JSON body
            var requestRefreshToken = Request.Cookies["refreshToken"] ?? model?.RefreshToken;

            if (string.IsNullOrWhiteSpace(requestRefreshToken))
            {
                return BadRequest("Refresh token is required.");
            }

            try
            {
                var clientIp = GetClientIpAddress();
                var result = await _authOperations.RefreshTokenAsync(model?.Token, requestRefreshToken, clientIp, cancellationToken);

                if (result != null)
                {
                    // Set new HttpOnly cookie for web clients
                    var cookieOptions = new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Lax,
                        Expires = DateTime.UtcNow.AddDays(7)
                    };
                    Response.Cookies.Append("refreshToken", result.RefreshToken!, cookieOptions);

                    return Ok(result);
                }

                return Unauthorized("Invalid or expired refresh token.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing token.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPost("forgot-password")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordModel model, CancellationToken cancellationToken = default)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.LoginUserName)) return BadRequest("Invalid request.");

            try
            {
                var success = await _authOperations.ForgotPasswordAsync(model.LoginUserName, cancellationToken);
                // Return OK even if not found to prevent user enumeration
                return Ok("If the user exists, a password reset link has been sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during forgot password.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPost("reset-password")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordModel model, CancellationToken cancellationToken = default)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Token) || string.IsNullOrWhiteSpace(model.NewPassword))
                return BadRequest("Invalid request.");

            try
            {
                var success = await _authOperations.ResetPasswordAsync(model.Token, model.NewPassword, cancellationToken);
                if (success) return Ok("Password reset successfully.");
                return BadRequest("Invalid or expired token.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during reset password.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPost("user/logout")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Logout(CancellationToken cancellationToken = default)
        {
            string? token = null;

            if (Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                var headerVal = authHeader.ToString().Trim();
                if (headerVal.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    token = headerVal.Substring("Bearer ".Length).Trim();
                }
            }

            if (string.IsNullOrWhiteSpace(token) && Request.Headers.TryGetValue("UserloginToken", out var customToken))
            {
                token = customToken.ToString().Trim();
            }

            if (string.IsNullOrWhiteSpace(token))
            {
                return BadRequest("Authorization token is required.");
            }

            try
            {
                var success = await _authOperations.RecordLogoutAsync(token, cancellationToken);

                // Clear the HttpOnly refresh token cookie
                Response.Cookies.Delete("refreshToken");

                if (success)
                {
                    return StatusCode(StatusCodes.Status200OK, "User successfully logged out.");
                }

                return StatusCode(StatusCodes.Status200OK, "Session already terminated or not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during user logout.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        private string? GetClientIpAddress()
        {
            if (Request.Headers.TryGetValue("X-Forwarded-For", out var forwardedFor) && !string.IsNullOrWhiteSpace(forwardedFor))
            {
                var ip = forwardedFor.ToString().Split(',')[0].Trim();
                if (!string.IsNullOrWhiteSpace(ip)) return ip;
            }

            if (Request.Headers.TryGetValue("X-Real-IP", out var realIp) && !string.IsNullOrWhiteSpace(realIp))
            {
                var ip = realIp.ToString().Trim();
                if (!string.IsNullOrWhiteSpace(ip)) return ip;
            }

            return HttpContext.Connection.RemoteIpAddress?.ToString();
        }
    }
}
