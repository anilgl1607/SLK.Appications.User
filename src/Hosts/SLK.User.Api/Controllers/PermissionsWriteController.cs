using Asp.Versioning;
using Core.Security;
using Microsoft.AspNetCore.Mvc;
using SLK.BServices.Contracts;
using SLK.Models;

namespace SLK.User.Api.Controllers
{
    [Route("eapi-permissions/v{version:apiVersion}")]
    [ApiVersion("1")]
    [ApiController]
    [AuthenticateUser]
    public class PermissionsWriteController : ControllerBase
    {
        private readonly IPermissionsWriteOperations _permissionsWriteOperations;
        private readonly ILogger<PermissionsWriteController> _logger;

        public PermissionsWriteController(IPermissionsWriteOperations permissionsWriteOperations, ILogger<PermissionsWriteController> logger)
        {
            _permissionsWriteOperations = permissionsWriteOperations;
            _logger = logger;
        }

        [HttpPost("permissions")]
        [ProducesResponseType(typeof(PermissionsModel), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddPermissions([FromBody] PermissionsModel permissions, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ModelState);
            }

            try
            {
                var result = await _permissionsWriteOperations.AddPermissionsAsync(permissions, cancellationToken);
                return StatusCode(StatusCodes.Status201Created, result);
            }catch(InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Invalid operation while adding permissions.");
                return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("AddPermissions request was canceled.");
                return StatusCode(StatusCodes.Status499ClientClosedRequest, "Request was canceled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding permissions.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPut("permissions/{id:long}")]
        [ProducesResponseType(typeof(PermissionsModel), StatusCodes.Status202Accepted)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdatePermissions(long id, [FromBody] PermissionsModel permissions, CancellationToken cancellationToken = default)
        {
            if (id != permissions.Id)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "Invalid permissions data or ID mismatch.");
            }
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ModelState);
            }

            try
            {
                var result = await _permissionsWriteOperations.UpdatePermissionsAsync(permissions, cancellationToken);
                return StatusCode(StatusCodes.Status202Accepted, result);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Permissions not found for update. PermissionId: {PermissionId}", id);
                return NotFound(ex.Message);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("UpdatePermissions request was canceled. PermissionId: {PermissionId}", id);
                return StatusCode(StatusCodes.Status499ClientClosedRequest, "Request was canceled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating permissions. PermissionId: {PermissionId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPost("StatusChanges/{id:long}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PermissionStatusChange(long id, [FromBody] ChangeStatusModel? model = null, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "A valid permission id is required.");
            }
            try
            {
                var success = await _permissionsWriteOperations.PermissionStatusChangeAsync(id, model?.Status??0, cancellationToken);
                if (!success)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Permission with ID {id} not found.");
                }

                return StatusCode(StatusCodes.Status204NoContent);
            }
            catch (OperationCanceledException e)
            {
                _logger.LogWarning(e, "Delete Permission request was canceled. PermissionId: {PermissionId}", id);
                return StatusCode(StatusCodes.Status499ClientClosedRequest, "Request was canceled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting Permission. PermissionId: {PermissionId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPost("permissions/assign")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AssignPermissions([FromBody] PermissionsAssignModel assignModel, CancellationToken cancellation = default)
        {
            if (assignModel.RoleId <= 0 && assignModel.UserId <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "Either RoleId or UserId must be provided.");
            }

            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ModelState);
            }

            try
            {
                var success = await _permissionsWriteOperations.AssignPermissionsAsync(assignModel, cancellation);
                return StatusCode(StatusCodes.Status200OK, success);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("AssignPermissions request was canceled.");
                return StatusCode(StatusCodes.Status499ClientClosedRequest, "Request was canceled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while assigning permissions.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpDelete("permissions/revoke")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RevokePermission([FromBody] RevokePermissionModel model, CancellationToken cancellationToken = default)
        {
            if (model == null || model.PermissionId <= 0) return BadRequest("Invalid model");

            try
            {
                var success = await _permissionsWriteOperations.RevokePermissionAsync(model, cancellationToken);
                if (success) return StatusCode(StatusCodes.Status200OK, "Permission revoked successfully");
                return StatusCode(StatusCodes.Status400BadRequest, "Failed to revoke permission (it may not exist).");
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Exception occured while revoking permission");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }
    }
}
