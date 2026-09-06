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

        [HttpPost("user/verify")]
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
                    Email = loginData.Email ?? string.Empty,
                    RoleId = loginData.RoleId
                };

                var token = _authService.GenerateJwtToken(loginModel, menuIds);

                return StatusCode(StatusCodes.Status200OK, new { Token = token, Email = loginData.Email ?? string.Empty,UserLoginId=loginData.UserLoginName ?? string.Empty });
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
            if (model == null || string.IsNullOrWhiteSpace(model.Token) || string.IsNullOrWhiteSpace(model.RefreshToken))
            {
                return BadRequest("Invalid token request.");
            }

            try
            {
                var newToken = await _authOperations.RefreshTokenAsync(model.Token, model.RefreshToken, cancellationToken);
                if (newToken != null) return Ok(new { Token = newToken });
                return Unauthorized("Invalid refresh token.");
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
    }
}
