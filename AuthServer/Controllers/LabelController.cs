using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AuthServer.Models;
using AuthServer.Services;

namespace AuthServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LabelController : ControllerBase
    {
        private readonly ILabelService _labelService;
        private readonly ILogger<LabelController> _logger;

        public LabelController(ILabelService labelService, ILogger<LabelController> logger)
        {
            _labelService = labelService;
            _logger = logger;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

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