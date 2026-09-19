using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SLK.BServices.Contracts;
using SLK.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SLK.User.Api.Controllers
{
    [Route("eapi-permissions/v{version:apiVersion}")]
    [ApiVersion("1")]
    [ApiController]
    public class PermissionsReadController : ControllerBase
    {
        private readonly IPermissionsReadOperations _permissionsReadOperations;
        private readonly ILogger<PermissionsReadController> _logger;

        public PermissionsReadController(IPermissionsReadOperations permissionsReadOperations, ILogger<PermissionsReadController> logger)
        {
            _permissionsReadOperations = permissionsReadOperations;
            _logger = logger;
        }

        [HttpGet("permissions/role/{roleId:long}")]
        [HttpGet("sidebar/role/{roleId:long}")]
        [ProducesResponseType(typeof(IList<long>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPermissionsByRoleId(long roleId, CancellationToken cancellationToken = default)
        {
            if (roleId <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "A valid role ID is required.");
            }

            try
            {
                var permissionIds = await _permissionsReadOperations.GetPermissionsByRoleIdAsync(roleId, cancellationToken);
                return StatusCode(StatusCodes.Status200OK, permissionIds);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("GetPermissionsByRoleId request was canceled. RoleId: {RoleId}", roleId);
                return StatusCode(StatusCodes.Status499ClientClosedRequest, "Request was canceled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching permissions for role. RoleId: {RoleId}", roleId);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpGet("permissions/user/{userId:long}")]
        [HttpGet("sidebar/user/{userId:long}")]
        [ProducesResponseType(typeof(IList<long>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPermissionsByUserId(long userId, CancellationToken cancellationToken = default)
        {
            if (userId <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "A valid user ID is required.");
            }

            try
            {
                var permissionIds = await _permissionsReadOperations.GetPermissionsByUserIdAsync(userId, cancellationToken);
                return StatusCode(StatusCodes.Status200OK, permissionIds);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("GetPermissionsByUserId request was canceled. UserId: {UserId}", userId);
                return StatusCode(StatusCodes.Status499ClientClosedRequest, "Request was canceled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching permissions for user. UserId: {UserId}", userId);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpGet("permissions")]
        [ProducesResponseType(typeof(IList<SidebarMenuModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllPermissions(CancellationToken cancellationToken = default)
        {
            try
            {
                var permissions = await _permissionsReadOperations.GetAllPermissionsAsync(cancellationToken);
                return StatusCode(StatusCodes.Status200OK, permissions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching all permissions.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpGet("permissions/{id:long}")]
        [ProducesResponseType(typeof(PermissionsModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPermissionById(long id, CancellationToken cancellationToken = default)
        {
            try
            {
                var permission = await _permissionsReadOperations.GetPermissionByIdAsync(id, cancellationToken);
                if (permission == null) return StatusCode(StatusCodes.Status404NotFound, $"Permission with ID {id} not found.");
                return StatusCode(StatusCodes.Status200OK, permission);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching permission.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpGet("permissions/type/{type}")]
        [ProducesResponseType(typeof(IList<PermissionsModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPermissionsByType(PermissionTypes type, CancellationToken cancellationToken = default)
        {
            if (!Enum.IsDefined(typeof(PermissionTypes), type))
            {
                return StatusCode(StatusCodes.Status400BadRequest, $"Invalid permission type: '{type}'.");
            }

            try
            {
                var permissions = await _permissionsReadOperations.GetPermissionsByTypeAsync(type, cancellationToken);
                return StatusCode(StatusCodes.Status200OK, permissions);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("GetPermissionsByType request was canceled. Type: {Type}", type);
                return StatusCode(StatusCodes.Status499ClientClosedRequest, "Request was canceled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching permissions by type: {Type}", type);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }
    }
}

