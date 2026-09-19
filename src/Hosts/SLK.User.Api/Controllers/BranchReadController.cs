using Asp.Versioning;
using Core.Data.Models;
using Core.Security;
using Microsoft.AspNetCore.Mvc;
using SLK.Models;
using SLK.Services.Operations.Contracts;

namespace SLK.User.Api.Controllers
{
    [Route("eapi-branch/v{version:apiVersion}")]
    [ApiVersion("1")]
    [ApiController]
    [AuthenticateUser]
    public class BranchReadController : ControllerBase
    {
        private readonly IBranchReadOperations _branchReadOperations;
        private readonly ILogger<BranchReadController> _logger;

        public BranchReadController(IBranchReadOperations branchReadOperations, ILogger<BranchReadController> logger)
        {
            _branchReadOperations = branchReadOperations;
            _logger = logger;
        }

        [HttpGet("branch/{id:long}")]
        [ProducesResponseType(typeof(BranchModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetBranchById(long id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "A valid branch ID is required.");
            }

            try
            {
                var branch = await _branchReadOperations.GetBranchByIdAsync(id, cancellationToken);

                if (branch == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Branch with ID {id} was not found.");
                }

                return StatusCode(StatusCodes.Status200OK, branch);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("GetBranchById request was canceled. BranchId: {BranchId}", id);
                return StatusCode(StatusCodes.Status499ClientClosedRequest, "Request was canceled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching branch. BranchId: {BranchId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [LoginAuthorizer(13)]
        [HttpPost("branch/search")]
        [ProducesResponseType(typeof(PaginatedResultModel<SearchBranchResultModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SearchBranch(FilterRequestModel filterRequest, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _branchReadOperations.SearchBranchesAsync(filterRequest, cancellationToken);
                if (response == null)
                {
                    _logger.LogInformation("Their is no branches with provided filter.");
                    return StatusCode(404, "Their is no branches with provided filter.");
                }
                return StatusCode(StatusCodes.Status200OK, response);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Exception occured while searching branches");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpGet("branch")]
        [ProducesResponseType(typeof(IList<BranchModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllBranches(CancellationToken cancellationToken = default)
        {
            try
            {
                var branches = await _branchReadOperations.GetAllBranchesAsync(cancellationToken);
                return StatusCode(StatusCodes.Status200OK, branches);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Exception occured while fetching all branches");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpGet("branch/user/{userId:long}")]
        [ProducesResponseType(typeof(IList<BranchModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetBranchesByUserId(long userId, CancellationToken cancellationToken = default)
        {
            if (userId <= 0) return BadRequest("Invalid User ID");

            try
            {
                var branches = await _branchReadOperations.GetBranchesByUserIdAsync(userId, cancellationToken);
                return StatusCode(StatusCodes.Status200OK, branches);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Exception occured while fetching branches by user id");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }
    }
}
