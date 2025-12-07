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
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _transactionService;
        private readonly ILogger<TransactionController> _logger;

        public TransactionController(ITransactionService transactionService, ILogger<TransactionController> logger)
        {
            _transactionService = transactionService;
            _logger = logger;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        [HttpPost]
        public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionRequest request)
        {
            try
            {
                var userId = GetUserId();
                var response = await _transactionService.CreateTransactionAsync(userId, request);
                
                if (!response.Success)
                {
                    return BadRequest(response);
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating transaction");
                return StatusCode(500, new TransactionResponse 
                { 
                    Success = false, 
                    Message = "An error occurred while creating transaction" 
                });
            }
        }

        [HttpPost("transfer")]
        public async Task<IActionResult> CreateTransfer([FromBody] CreateTransferRequest request)
        {
            try
            {
                var userId = GetUserId();
                var response = await _transactionService.CreateTransferAsync(userId, request);
                
                if (!response.Success)
                {
                    return BadRequest(response);
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating transfer");
                return StatusCode(500, new TransactionResponse 
                { 
                    Success = false, 
                    Message = "An error occurred while creating transfer" 
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTransactions(
            [FromQuery] int? accountId = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var userId = GetUserId();
                var response = await _transactionService.GetTransactionsAsync(userId, accountId, startDate, endDate);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving transactions");
                return StatusCode(500, new TransactionResponse 
                { 
                    Success = false, 
                    Message = "An error occurred while retrieving transactions" 
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            try
            {
                var userId = GetUserId();
                var response = await _transactionService.DeleteTransactionAsync(userId, id);
                
                if (!response.Success)
                {
                    return BadRequest(response);
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting transaction");
                return StatusCode(500, new TransactionResponse 
                { 
                    Success = false, 
                    Message = "An error occurred while deleting transaction" 
                });
            }
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            try
            {
                var userId = GetUserId();
                var response = await _transactionService.GetDashboardAsync(userId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving dashboard");
                return StatusCode(500, new DashboardResponse 
                { 
                    Success = false
                });
            }
        }
    }
}