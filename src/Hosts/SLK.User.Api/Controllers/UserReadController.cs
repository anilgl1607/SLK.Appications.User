using Asp.Versioning;
using Core.Data.Models;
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
    public class UserReadController : ControllerBase
    {
        private readonly IUserReadOperations _userReadOperations;
        private readonly ILogger<UserReadController> _logger;

        public UserReadController(IUserReadOperations userReadOperations, ILogger<UserReadController> logger)
        {
            _userReadOperations = userReadOperations;
            _logger = logger;
        }
        [LoginAuthorizer(14)]
        [HttpGet("user/{id:long}")]
        [ProducesResponseType(typeof(UserModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetUserById(long id, CancellationToken cancellationToken = default)
        {
            var dd = HttpContext.Request;
            if (id <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "A valid user ID is required.");
            }

            try
            {
                var user = await _userReadOperations.GetUserByIdAsync(id, cancellationToken);

                if (user == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"User with ID {id} was not found.");
                }

                return StatusCode(StatusCodes.Status200OK, user);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("GetUserById request was canceled. UserId: {UserId}", id);
                return StatusCode(StatusCodes.Status499ClientClosedRequest, "Request was canceled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching user. UserId: {UserId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPost("user/search")]
        [ProducesResponseType(typeof(PaginatedResultModel<SearchUserResultModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SearchUser(FilterRequestModel filterRequest, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _userReadOperations.SearchUsers(filterRequest, cancellationToken);
                if (response == null)
                {
                    _logger.LogInformation("Their is no users with provided filter.");
                    return StatusCode(404, "Their is no users with provided filter.");
                }
                return StatusCode(StatusCodes.Status200OK, response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Exception occured while searching user");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpGet("user")]
        [ProducesResponseType(typeof(IList<UserModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllUsers(CancellationToken cancellationToken = default)
        {
            try
            {
                var users = await _userReadOperations.GetAllUsersAsync(cancellationToken);
                return StatusCode(StatusCodes.Status200OK, users);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Exception occured while fetching all users");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPost("user/branch-users/search")]
        [HttpPost("branchassignusers")]
        [ProducesResponseType(typeof(PaginatedResultModel<SearchBranchUserResultModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SearchBranchUsers([FromBody] FilterRequestModel filterRequest, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _userReadOperations.SearchBranchUsersAsync(filterRequest, cancellationToken);
                if (response == null)
                {
                    _logger.LogInformation("Their is no users with provided filter.");
                    return StatusCode(StatusCodes.Status404NotFound, "Their is no users with provided filter.");
                }
                return StatusCode(StatusCodes.Status200OK, response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Exception occurred while searching branch users");
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }
    }
}
