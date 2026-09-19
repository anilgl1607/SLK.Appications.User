using Asp.Versioning;
using Core.Data.Models;
using Core.Security;
using Microsoft.AspNetCore.Mvc;
using SLK.Models;
using SLK.Services.Operations.Contracts;

namespace SLK.User.Api.Controllers
{
    [Route("eapi-role/v{version:apiVersion}")]
    [ApiVersion("1")]
    [ApiController]
    [AuthenticateUser]
    public class RoleReadController : ControllerBase
    {
        private readonly IRoleReadOperations _roleReadOperations;
        private readonly ILogger<RoleReadController> _logger;

        public RoleReadController(IRoleReadOperations roleReadOperations, ILogger<RoleReadController> logger)
        {
            _roleReadOperations = roleReadOperations;
            _logger = logger;
        }

        [HttpGet("role/{id:long}")]
        [ProducesResponseType(typeof(RoleModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetRoleById(long id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "A valid role ID is required.");
            }

            try
            {
                var role = await _roleReadOperations.GetRoleByIdAsync(id, cancellationToken);

                if (role == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Role with ID {id} was not found.");
                }

                return StatusCode(StatusCodes.Status200OK, role);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("GetRoleById request was canceled. RoleId: {RoleId}", id);
                return StatusCode(StatusCodes.Status499ClientClosedRequest, "Request was canceled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching role. RoleId: {RoleId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [LoginAuthorizer(9)]
        [HttpPost("role/search")]
        [ProducesResponseType(typeof(PaginatedResultModel<SearchRoleResultModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SearchRole(FilterRequestModel filterRequest, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _roleReadOperations.SearchRolesAsync(filterRequest, cancellationToken);
                if (response == null)
                {
                    _logger.LogInformation("Their is no roles with provided filter.");
                    return StatusCode(404, "Their is no roles with provided filter.");
                }
                return StatusCode(StatusCodes.Status200OK, response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Exception occured while searching roles");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpGet("role")]
        [ProducesResponseType(typeof(IList<RoleModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllRoles(CancellationToken cancellationToken = default)
        {
            try
            {
                var roles = await _roleReadOperations.GetAllRolesAsync(cancellationToken);
                return StatusCode(StatusCodes.Status200OK, roles);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Exception occured while fetching all roles");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }
    }
}

