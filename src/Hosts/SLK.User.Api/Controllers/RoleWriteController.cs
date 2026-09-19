using Asp.Versioning;
using Core.Security;
using Microsoft.AspNetCore.Mvc;
using SLK.BServices.Contracts;
using SLK.Models;

namespace SLK.User.Api.Controllers
{
    [Route("eapi-role/v{version:apiVersion}")]
    [ApiVersion("1")]
    [ApiController]
    [AuthenticateUser]
    public class RoleWriteController : ControllerBase
    {
        private readonly IRoleWriteOperations _roleWriteOperations;
        private readonly ILogger<RoleWriteController> _logger;
        public RoleWriteController(IRoleWriteOperations roleWriteOperations, ILogger<RoleWriteController> logger)
        {
            _roleWriteOperations = roleWriteOperations;
            _logger = logger;
        }

        [HttpPost("role")]
        [ProducesResponseType(typeof(RoleModel), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddRole([FromBody] RoleModel request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ModelState);
            }

            try
            {
                var result = await _roleWriteOperations.AddRoleAsync(request, cancellationToken);

                if (result.ErrorCode > 0)
                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }

                return StatusCode(StatusCodes.Status201Created, result);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation failed while adding role: {Message}", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding role.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPut("role/{id:long}")]
        [ProducesResponseType(typeof(RoleModel), StatusCodes.Status202Accepted)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateRole(long id, [FromBody] RoleModel request, CancellationToken cancellationToken)
        {
            if (id != request.Id)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "Invalid role data or ID mismatch.");
            }
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ModelState);
            }

            try
            {
                var result = await _roleWriteOperations.UpdateRoleAsync(request, cancellationToken);

                if (result.ErrorCode > 0)
                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }

                return StatusCode(StatusCodes.Status202Accepted, result);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Role not found for update. RoleId: {RoleId}", id);
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation failed while updating role. RoleId: {RoleId}, Message: {Message}", id, ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating role. RoleId: {RoleId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPut("role/{id:long}/change-status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status499ClientClosedRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ChangeRoleStatus(long id, [FromBody] ChangeStatusModel? model = null, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "A valid role id is required.");
            }
            try
            {
                var success = await _roleWriteOperations.ChangeRoleStatusAsync(id, model?.Status, cancellationToken);
                if (!success)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Role with ID {id} not found.");
                }

                return StatusCode(StatusCodes.Status200OK, "Role status changed successfully.");
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Role not found for status change. RoleId: {RoleId}", id);
                return StatusCode(StatusCodes.Status404NotFound, ex.Message);
            }
            catch (OperationCanceledException e)
            {
                _logger.LogWarning(e, "Change Role status request was canceled. RoleId: {RoleId}", id);
                return StatusCode(StatusCodes.Status499ClientClosedRequest, "Request was canceled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while changing Role status. Role Id: {RoleId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

    }
}
