using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AuthServer.Models;
using AuthServer.Services;

namespace AuthServer.Controllers
{
    /// <summary>
    /// Manages user accounts.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly ILogger<AccountController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountController"/> class.
        /// </summary>
        /// <param name="accountService">The account service.</param>
        /// <param name="logger">The logger.</param>
        public AccountController(IAccountService accountService, ILogger<AccountController> logger)
        {
            _accountService = accountService;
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
        /// Creates a new account.
        /// </summary>
        /// <param name="request">The request to create an account.</param>
        /// <returns>An asynchronous task that returns the action result.</returns>
        [HttpPost]
        public async Task<IActionResult> CreateAccount([FromBody] CreateAccountRequest request)
        {
            try
            {
                var userId = GetUserId();
                var response = await _accountService.CreateAccountAsync(userId, request);
                
                if (!response.Success)
                {
                    return BadRequest(response);
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating account");
                return StatusCode(500, new AccountResponse 
                { 
                    Success = false, 
                    Message = "An error occurred while creating account" 
                });
            }
        }

        /// <summary>
        /// Gets all accounts for the user.
        /// </summary>
        /// <returns>An asynchronous task that returns the action result.</returns>
        [HttpGet]
        public async Task<IActionResult> GetAccounts()
        {
            try
            {
                var userId = GetUserId();
                var response = await _accountService.GetAccountsAsync(userId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving accounts");
                return StatusCode(500, new AccountResponse 
                { 
                    Success = false, 
                    Message = "An error occurred while retrieving accounts" 
                });
            }
        }

        /// <summary>
        /// Gets an account by its ID.
        /// </summary>
        /// <param name="id">The account ID.</param>
        /// <returns>An asynchronous task that returns the action result.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAccount(int id)
        {
            try
            {
                var userId = GetUserId();
                var response = await _accountService.GetAccountByIdAsync(userId, id);
                
                if (!response.Success)
                {
                    return NotFound(response);
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving account");
                return StatusCode(500, new AccountResponse 
                { 
                    Success = false, 
                    Message = "An error occurred while retrieving account" 
                });
            }
        }

        /// <summary>
        /// Updates an account.
        /// </summary>
        /// <param name="id">The account ID.</param>
        /// <param name="request">The request to update an account.</param>
        /// <returns>An asynchronous task that returns the action result.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAccount(int id, [FromBody] UpdateAccountRequest request)
        {
            try
            {
                var userId = GetUserId();
                var response = await _accountService.UpdateAccountAsync(userId, id, request);
                
                if (!response.Success)
                {
                    return BadRequest(response);
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating account");
                return StatusCode(500, new AccountResponse 
                { 
                    Success = false, 
                    Message = "An error occurred while updating account" 
                });
            }
        }

        /// <summary>
        /// Deletes an account.
        /// </summary>
        /// <param name="id">The account ID.</param>
        /// <returns>An asynchronous task that returns the action result.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAccount(int id)
        {
            try
            {
                var userId = GetUserId();
                var response = await _accountService.DeleteAccountAsync(userId, id);
                
                if (!response.Success)
                {
                    return BadRequest(response);
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting account");
                return StatusCode(500, new AccountResponse 
                { 
                    Success = false, 
                    Message = "An error occurred while deleting account" 
                });
            }
        }
    }
}