using System;
using System.Threading;
using System.Threading.Tasks;
using Asp.Versioning;
using Core.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SLK.BServices.Contracts;
using SLK.Models;

namespace SLK.User.Api.Controllers
{
    [Route("eapi-common/v{version:apiVersion}")]
    [ApiVersion("1")]
    [ApiController]
    [AuthenticateUser]
    public class CommonWriteController : ControllerBase
    {
        private readonly ICommonWriteOperations _writeOperations;
        private readonly ILogger<CommonWriteController> _logger;

        public CommonWriteController(ICommonWriteOperations writeOperations, ILogger<CommonWriteController> logger)
        {
            _writeOperations = writeOperations;
            _logger = logger;
        }

        // --- Category ---
        [HttpPost("category")]
        [ProducesResponseType(typeof(CategoryModel), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddCategory([FromBody] CategoryModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ModelState);
            }

            try
            {
                var result = await _writeOperations.AddCategoryAsync(model, cancellationToken);

                if (result.ErrorCode > 0)
                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }

                return StatusCode(StatusCodes.Status201Created, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while adding category.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while adding category.");
            }
        }

        [HttpPut("category/{id}")]
        [ProducesResponseType(typeof(CategoryModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCategory(long id, [FromBody] CategoryModel model, CancellationToken cancellationToken)
        {
            if (id != model.Id)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "ID mismatch");
            }
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ModelState);
            }

            try
            {
                var result = await _writeOperations.UpdateCategoryAsync(model, cancellationToken);

                if (result.ErrorCode > 0)
                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }

                return StatusCode(StatusCodes.Status200OK, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while updating category.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while updating category.");
            }
        }

        [HttpPut("category/{id}/status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ChangeCategoryStatus(long id, [FromBody] ChangeStatusModel model, CancellationToken cancellationToken)
        {
            try
            {
                var success = await _writeOperations.ChangeCategoryStatusAsync(id, model.Status, cancellationToken);
                if (!success)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Category with ID {id} not found.");
                }
                return StatusCode(StatusCodes.Status200OK, "Status changed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while changing category status.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while changing category status.");
            }
        }

        // --- Category Item ---
        [HttpPost("category-item")]
        [ProducesResponseType(typeof(CategoryItemModel), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddCategoryItem([FromBody] CategoryItemModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ModelState);
            }

            try
            {
                var result = await _writeOperations.AddCategoryItemAsync(model, cancellationToken);

                if (result.ErrorCode > 0)
                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }

                return StatusCode(StatusCodes.Status201Created, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while adding category item.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while adding category item.");
            }
        }

        [HttpPut("category-item/{id}")]
        [ProducesResponseType(typeof(CategoryItemModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCategoryItem(long id, [FromBody] CategoryItemModel model, CancellationToken cancellationToken)
        {
            if (id != model.Id)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "ID mismatch");
            }
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ModelState);
            }

            try
            {
                var result = await _writeOperations.UpdateCategoryItemAsync(model, cancellationToken);

                if (result.ErrorCode > 0)
                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }

                return StatusCode(StatusCodes.Status200OK, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while updating category item.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while updating category item.");
            }
        }

        [HttpPut("category-item/{id}/status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ChangeCategoryItemStatus(long id, [FromBody] ChangeStatusModel model, CancellationToken cancellationToken)
        {
            try
            {
                var success = await _writeOperations.ChangeCategoryItemStatusAsync(id, model.Status, cancellationToken);
                if (!success)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Category Item with ID {id} not found.");
                }
                return StatusCode(StatusCodes.Status200OK, "Status changed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while changing category item status.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while changing category item status.");
            }
        }

        // --- Item Group ---
        [HttpPost("item-group")]
        [ProducesResponseType(typeof(ItemGroupModel), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddItemGroup([FromBody] ItemGroupModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ModelState);
            }

            try
            {
                var result = await _writeOperations.AddItemGroupAsync(model, cancellationToken);

                if (result.ErrorCode > 0)
                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }

                return StatusCode(StatusCodes.Status201Created, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while adding item group.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while adding item group.");
            }
        }

        [HttpPut("item-group/{id}")]
        [ProducesResponseType(typeof(ItemGroupModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateItemGroup(long id, [FromBody] ItemGroupModel model, CancellationToken cancellationToken)
        {
            if (id != model.Id)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "ID mismatch");
            }
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ModelState);
            }

            try
            {
                var result = await _writeOperations.UpdateItemGroupAsync(model, cancellationToken);

                if (result.ErrorCode > 0)
                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }

                return StatusCode(StatusCodes.Status200OK, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while updating item group.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while updating item group.");
            }
        }

        [HttpPut("item-group/{id}/status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ChangeItemGroupStatus(long id, [FromBody] ChangeStatusModel model, CancellationToken cancellationToken)
        {
            try
            {
                var success = await _writeOperations.ChangeItemGroupStatusAsync(id, model.Status, cancellationToken);
                if (!success)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Item Group with ID {id} not found.");
                }
                return StatusCode(StatusCodes.Status200OK, "Status changed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while changing item group status.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while changing item group status.");
            }
        }
    }
}
