using Asp.Versioning;
using Core.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SLK.BServices.Contracts;
using SLK.Models;
using SLK.Services.Operations.Contracts;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SLK.User.Api.Controllers
{
    [Route("eapi-systemconfig/v{version:apiVersion}")]
    [ApiVersion("1")]
    [ApiController]
    [AuthenticateUser]
    public class SystemConfigController : ControllerBase
    {
        private readonly ISystemConfigReadOperations _readOperations;
        private readonly ISystemConfigWriteOperations _writeOperations;
        private readonly ILogger<SystemConfigController> _logger;

        public SystemConfigController(
            ISystemConfigReadOperations readOperations,
            ISystemConfigWriteOperations writeOperations,
            ILogger<SystemConfigController> logger)
        {
            _readOperations = readOperations;
            _writeOperations = writeOperations;
            _logger = logger;
        }

        [HttpGet("systemconfig")]
        [ProducesResponseType(typeof(SystemConfigModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSystemConfig(CancellationToken cancellationToken = default)
        {
            try
            {
                var config = await _readOperations.GetSystemConfigAsync(cancellationToken);
                if (config == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound, "System configuration was not found.");
                }

                return StatusCode(StatusCodes.Status200OK, config);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching system configuration.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpGet("systemconfig/{id:long}")]
        [ProducesResponseType(typeof(SystemConfigModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSystemConfigById(long id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "A valid config ID is required.");
            }

            try
            {
                var config = await _readOperations.GetSystemConfigByIdAsync(id, cancellationToken);
                if (config == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound, $"System configuration with ID {id} was not found.");
                }

                return StatusCode(StatusCodes.Status200OK, config);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching system configuration with ID {ConfigId}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPost("systemconfig")]
        [ProducesResponseType(typeof(SystemConfigModel), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddSystemConfig([FromBody] SystemConfigModel request, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ModelState);
            }

            try
            {
                var result = await _writeOperations.AddSystemConfigAsync(request, cancellationToken);
                if (result.ErrorCode > 0)
                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }

                return StatusCode(StatusCodes.Status201Created, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding system configuration.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPut("systemconfig/{id:long}")]
        [ProducesResponseType(typeof(SystemConfigModel), StatusCodes.Status202Accepted)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateSystemConfig(long id, [FromBody] SystemConfigModel request, CancellationToken cancellationToken = default)
        {
            if (id != request.Id)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "Invalid config data or ID mismatch.");
            }

            if (!ModelState.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ModelState);
            }

            try
            {
                var result = await _writeOperations.UpdateSystemConfigAsync(request, cancellationToken);
                if (result.ErrorCode > 0)
                {
                    return StatusCode(result.ErrorCode, result.ErrorMessage);
                }

                return StatusCode(StatusCodes.Status202Accepted, result);
            }
            catch (KeyNotFoundException knf)
            {
                _logger.LogWarning(knf, "System configuration with ID {ConfigId} was not found.", id);
                return StatusCode(StatusCodes.Status404NotFound, knf.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating system configuration with ID {ConfigId}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }
    }
}

