using Asp.Versioning;
using Core.Security;
using Microsoft.AspNetCore.Mvc;
using SLK.BServices.Contracts;
using SLK.Models;

namespace SLK.User.Api.Controllers
{
    [Route("eapi-branch/v{version:apiVersion}")]
    [ApiVersion("1")]
    [ApiController]
    [AuthenticateUser]
    public class BranchWriteController : ControllerBase
    {
        private readonly IBranchWriteOperations _writeOperations;
        private readonly ILogger<BranchWriteController> _logger;

        public BranchWriteController(IBranchWriteOperations writeOperations, ILogger<BranchWriteController> logger)
        {
            _writeOperations = writeOperations;
            _logger = logger;
        }

        [LoginAuthorizer(11)]
        [HttpPost("branch")]
        [ProducesResponseType(typeof(BranchModel), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddBranch([FromBody] BranchModel branch, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ModelState);
            }

            try
            {
                var result = await _writeOperations.AddBranchAsync(branch, cancellationToken);

                if (result.ErrorCode > 0)
                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }

                return StatusCode(StatusCodes.Status201Created, result);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation failed while adding branch: {Message}", ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding branch.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPut("branch/{id:long}")]
        [ProducesResponseType(typeof(BranchModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateBranch(long id, [FromBody] BranchModel branch, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "A valid branch id is required.");
            }

            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ModelState);
            }

            try
            {
                branch.Id = id;
                var result = await _writeOperations.UpdateBranchAsync(branch, cancellationToken);

                if (result.ErrorCode > 0)
                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Branch not found for update. BranchId: {BranchId}", id);
                return StatusCode(StatusCodes.Status404NotFound, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation failed while updating branch. BranchId: {BranchId}, Message: {Message}", id, ex.Message);
                return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating branch. BranchId: {BranchId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPut("branch/{id:long}/change-status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status499ClientClosedRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ChangeBranchStatus(long id, [FromBody] ChangeStatusModel? model = null, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "A valid branch id is required.");
            }

            try
            {
                var success = await _writeOperations.ChangeBranchStatusAsync(id, model?.Status, cancellationToken);
                if (!success)
                {
                    return NotFound($"Branch with id {id} was not found.");
                }

                return StatusCode(StatusCodes.Status200OK, "Branch status changed successfully.");
            }
            catch (KeyNotFoundException e)
            {
                _logger.LogError(e, "Branch not found with Id: {BranchId}", id);
                return StatusCode(StatusCodes.Status404NotFound, e.Message);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Change Branch status request was canceled. BranchId: {BranchId}", id);
                return StatusCode(StatusCodes.Status499ClientClosedRequest, "Request was canceled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while changing branch status. BranchId: {BranchId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPost("branch/assign/{userId}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AssignBranch(long userId, [FromBody] BranchAssignInfo branchAssign, CancellationToken cancellationToken = default)
        {
            if (userId <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "User Id required.");
            }
            try
            {
                var result = await _writeOperations.AssignBranch(userId, branchAssign, cancellationToken);

                if (result.ErrorCode > 0)

                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }

                return StatusCode(StatusCodes.Status201Created, result);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "User not found for branch assignment. UserId: {UserId}", userId);
                return StatusCode(StatusCodes.Status404NotFound, ex.Message);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "While Assigning Branches to User Id exception occured.");
                return StatusCode(StatusCodes.Status500InternalServerError, "While Assigning Branches to User Id exception occured.");
            }
        }
    }
}
