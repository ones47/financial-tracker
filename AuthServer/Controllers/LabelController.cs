using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AuthServer.Models;
using AuthServer.Services;

namespace AuthServer.Controllers
{
    /// <summary>
    /// Manages labels.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LabelController : ControllerBase
    {
        private readonly ILabelService _labelService;
        private readonly ILogger<LabelController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="LabelController"/> class.
        /// </summary>
        /// <param name="labelService">The label service.</param>
        /// <param name="logger">The logger.</param>
        public LabelController(ILabelService labelService, ILogger<LabelController> logger)
        {
            _labelService = labelService;
            _logger = logger;
        }

        /// <summary>
        /// Gets the user ID from the claims.
        /// </summary>
        /// <returns>The user ID.</returns>
        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        /// <summary>
        /// Gets all labels for the user.
        /// </summary>
        /// <returns>An asynchronous task that returns the action result.</returns>
        [HttpGet]
        public async Task<IActionResult> GetLabels()
        {
            try
            {
                var userId = GetUserId();
                var response = await _labelService.GetLabelsAsync(userId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving labels");
                return StatusCode(500, new LabelResponse 
                { 
                    Success = false, 
                    Message = "An error occurred while retrieving labels" 
                });
            }
        }

        /// <summary>
        /// Creates a new label.
        /// </summary>
        /// <param name="request">The request to create a label.</param>
        /// <returns>An asynchronous task that returns the action result.</returns>
        [HttpPost]
        public async Task<IActionResult> CreateLabel([FromBody] CreateLabelRequest request)
        {
            try
            {
                var userId = GetUserId();
                var response = await _labelService.CreateLabelAsync(userId, request);
                
                if (!response.Success)
                {
                    return BadRequest(response);
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating label");
                return StatusCode(500, new LabelResponse 
                { 
                    Success = false, 
                    Message = "An error occurred while creating label" 
                });
            }
        }

        /// <summary>
        /// Deletes a label.
        /// </summary>
        /// <param name="id">The label ID.</param>
        /// <returns>An asynchronous task that returns the action result.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLabel(int id)
        {
            try
            {
                var userId = GetUserId();
                var response = await _labelService.DeleteLabelAsync(userId, id);
                
                if (!response.Success)
                {
                    return BadRequest(response);
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting label");
                return StatusCode(500, new LabelResponse 
                { 
                    Success = false, 
                    Message = "An error occurred while deleting label" 
                });
            }
        }
    }
}