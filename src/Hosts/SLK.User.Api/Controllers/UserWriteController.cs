using Asp.Versioning;
using Core.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLK.Models;
using SLK.Services.Operations.Contracts;

namespace SLK.User.Api.Controllers
{
    [AuthenticateUser]
    [Route("eapi-user/v{version:apiVersion}")]
    [ApiVersion("1")]
    [ApiController]
    public class UserWriteController : ControllerBase
    {
        private readonly IUserWriteOperations _writeOperations;
        private readonly ILogger<UserWriteController> _logger;

        public UserWriteController(IUserWriteOperations userWriteOperations, ILogger<UserWriteController> logger)
        {
            _writeOperations = userWriteOperations;
            _logger = logger;
        }

        [HttpPost("user")]
        [ProducesResponseType(typeof(UserModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddUser([FromBody] UserModel user, CancellationToken cancellationToken = default)
        {

            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ModelState);
            }

            try
            {
                var result = await _writeOperations.AddUserAsync(user, cancellationToken);

                if (result.ErrorCode > 0)
                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }

                return StatusCode(StatusCodes.Status201Created, result);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation failed while adding user: {Message}", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("AddUser request was canceled.");
                return StatusCode(StatusCodes.Status499ClientClosedRequest, "Request was canceled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding user.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPut("user/{id:long}")]
        [ProducesResponseType(typeof(UserModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateUser(long id, [FromBody] UserModel user, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "A valid user id is required.");
            }

            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ModelState);
            }

            try
            {
                user.Id = id;
                var result = await _writeOperations.UpdateUserAsync(user, cancellationToken);
                if (result.ErrorCode > 0)
                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "User not found for update. UserId: {UserId}", id);
                return StatusCode(StatusCodes.Status404NotFound, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation failed while updating user. UserId: {UserId}, Message: {Message}", id, ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("UpdateUser request was canceled. UserId: {UserId}", id);
                return StatusCode(StatusCodes.Status499ClientClosedRequest, "Request was canceled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating user. UserId: {UserId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpDelete("user/{id:long}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteUser(long id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "A valid user id is required.");
            }

            try
            {
                var isDeleted = await _writeOperations.DeleteUserAsync(id, cancellationToken);
                if (!isDeleted)
                {
                    return NotFound($"User with id {id} was not found or is already deleted.");
                }

                return StatusCode(StatusCodes.Status204NoContent);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("SoftDeleteUser request was canceled. UserId: {UserId}", id);
                return StatusCode(StatusCodes.Status499ClientClosedRequest, "Request was canceled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting user. UserId: {UserId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPut("user/{id:long}/change-status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ChangeStatus(long id, [FromBody] ChangeStatusModel model, CancellationToken cancellationToken = default)
        {
            if (id <= 0 || model == null) return BadRequest("Invalid Request");

            try
            {
                var success = await _writeOperations.ChangeStatusAsync(id, model, cancellationToken);
                if (success) return StatusCode(StatusCodes.Status200OK, "User status changed successfully");
                return StatusCode(StatusCodes.Status404NotFound, $"User with ID {id} was not found.");
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Exception occured while changing user status");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [LoginAuthorizer(15)]
        [HttpPut("user/{id:long}/change-password")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ChangePassword(long id, [FromBody] ChangePasswordModel model, CancellationToken cancellationToken = default)
        {
            if (id <= 0 || model == null || string.IsNullOrWhiteSpace(model.NewPassword)) return BadRequest("Invalid Request");

            try
            {
                var response = await _writeOperations.ChangePasswordAsync(id, model, cancellationToken);
                if(response.model.ErrorCode>0)
                {
                    return StatusCode(response.model.ErrorCode, response.model.ErrorMessage);
                }
                if (!response.isSuccess)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"User with ID {id} was not found or old password is incorrect.");
                }
                else return StatusCode(StatusCodes.Status200OK, "User password changed successfully");
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Exception occured while changing user password");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }
    }
}
