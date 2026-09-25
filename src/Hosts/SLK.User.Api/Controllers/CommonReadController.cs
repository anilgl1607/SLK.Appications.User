using System;
using System.Threading;
using System.Threading.Tasks;
using Asp.Versioning;
using Core.Data.Models;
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
    public class CommonReadController : ControllerBase
    {
        private readonly ICommonReadOperations _readOperations;
        private readonly ILogger<CommonReadController> _log;

        public CommonReadController(ICommonReadOperations readOperations, ILogger<CommonReadController> log)
        {
            _readOperations = readOperations;
            _log = log;
        }

        // --- Category ---
        [HttpGet("category/{id}")]
        [ProducesResponseType(typeof(CategoryModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCategoryById(long id, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _readOperations.GetCategoryByIdAsync(id, cancellationToken);
                if (result == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Category with ID {id} not found.");
                }

                if (result.ErrorCode > 0)
                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }

                return StatusCode(StatusCodes.Status200OK, result);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Exception occurred while fetching category with ID {Id}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while fetching category.");
            }
        }

        [HttpPost("category/search")]
        [ProducesResponseType(typeof(PaginatedResultModel<CategoryModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SearchCategories([FromBody] FilterRequestModel request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _readOperations.SearchCategoriesAsync(request, cancellationToken);
                return StatusCode(StatusCodes.Status200OK, result);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Exception occurred while searching categories.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while searching categories.");
            }
        }

        // --- Category Item ---
        [HttpGet("category-item/{id}")]
        [ProducesResponseType(typeof(CategoryItemModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCategoryItemById(long id, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _readOperations.GetCategoryItemByIdAsync(id, cancellationToken);
                if (result == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Category Item with ID {id} not found.");
                }

                if (result.ErrorCode > 0)
                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }

                return StatusCode(StatusCodes.Status200OK, result);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Exception occurred while fetching category item with ID {Id}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while fetching category item.");
            }
        }

        [HttpPost("category-item/search")]
        [ProducesResponseType(typeof(PaginatedResultModel<CategoryItemModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SearchCategoryItems([FromBody] FilterRequestModel request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _readOperations.SearchCategoryItemsAsync(request, cancellationToken);
                return StatusCode(StatusCodes.Status200OK, result);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Exception occurred while searching category items.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while searching category items.");
            }
        }

        // --- Item Group ---
        [HttpGet("item-group/{id}")]
        [ProducesResponseType(typeof(ItemGroupModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetItemGroupById(long id, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _readOperations.GetItemGroupByIdAsync(id, cancellationToken);
                if (result == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"Item Group with ID {id} not found.");
                }

                if (result.ErrorCode > 0)
                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }

                return StatusCode(StatusCodes.Status200OK, result);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Exception occurred while fetching item group with ID {Id}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while fetching item group.");
            }
        }

        [HttpPost("item-group/search")]
        [ProducesResponseType(typeof(PaginatedResultModel<ItemGroupModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SearchItemGroups([FromBody] FilterRequestModel request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _readOperations.SearchItemGroupsAsync(request, cancellationToken);
                return StatusCode(StatusCodes.Status200OK, result);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Exception occurred while searching item groups.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while searching item groups.");
            }
        }

        [HttpGet("columns/{code}")]
        [ProducesResponseType(typeof(ColumnsModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetColumnConfig(string code, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return StatusCode(StatusCodes.Status400BadRequest, "Provide Code for you are requesting columns.");
            }

            try
            {
                var result = await _readOperations.GetColumnConfig(code, cancellationToken);
                
                if (result.ErrorCode > 0)
                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }

                return StatusCode(StatusCodes.Status200OK, result);
            }
            catch (Exception e)
            {
                _log.LogError(e, "Exception occurred while fetching column configuration for code: {Code}", code);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred while fetching column configuration.");
            }
        }
    }
}
