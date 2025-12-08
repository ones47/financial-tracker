using Microsoft.EntityFrameworkCore;
using AuthServer.Data;
using AuthServer.Models;

namespace AuthServer.Services
{
    /// <summary>
    /// The account service interface.
    /// </summary>
    public interface IAccountService
    {
        /// <summary>
        /// Creates a new account.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="request">The request to create an account.</param>
        /// <returns>An asynchronous task that returns the account response.</returns>
        Task<AccountResponse> CreateAccountAsync(int userId, CreateAccountRequest request);

        /// <summary>
        /// Gets all accounts for the user.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <returns>An asynchronous task that returns the account response.</returns>
        Task<AccountResponse> GetAccountsAsync(int userId);

        /// <summary>
        /// Gets an account by its ID.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="accountId">The account ID.</param>
        /// <returns>An asynchronous task that returns the account response.</returns>
        Task<AccountResponse> GetAccountByIdAsync(int userId, int accountId);

        /// <summary>
        /// Updates an account.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="accountId">The account ID.</param>
        /// <param name="request">The request to update an account.</param>
        /// <returns>An asynchronous task that returns the account response.</returns>
        Task<AccountResponse> UpdateAccountAsync(int userId, int accountId, UpdateAccountRequest request);

        /// <summary>
        /// Deletes an account.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="accountId">The account ID.</param>
        /// <returns>An asynchronous task that returns the account response.</returns>
        Task<AccountResponse> DeleteAccountAsync(int userId, int accountId);
    }

    /// <summary>
    /// The account service.
    /// </summary>
    public class AccountService : IAccountService
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountService"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public AccountService(AppDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public async Task<AccountResponse> CreateAccountAsync(int userId, CreateAccountRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.AccountName))
            {
                return new AccountResponse { Success = false, Message = "Account name is required" };
            }

            var account = new Account
            {
                UserId = userId,
                AccountName = request.AccountName,
                AccountType = request.AccountType,
                InitialBalance = request.InitialBalance,
                CurrentBalance = request.InitialBalance,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            return new AccountResponse
            {
                Success = true,
                Message = "Account created successfully",
                Account = MapToDto(account)
            };
        }

        /// <inheritdoc />
        public async Task<AccountResponse> GetAccountsAsync(int userId)
        {
            var accounts = await _context.Accounts
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return new AccountResponse
            {
                Success = true,
                Message = "Accounts retrieved successfully",
                Accounts = accounts.Select(MapToDto).ToList()
            };
        }

        /// <inheritdoc />
        public async Task<AccountResponse> GetAccountByIdAsync(int userId, int accountId)
        {
            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Id == accountId && a.UserId == userId);

            if (account == null)
            {
                return new AccountResponse { Success = false, Message = "Account not found" };
            }

            return new AccountResponse
            {
                Success = true,
                Message = "Account retrieved successfully",
                Account = MapToDto(account)
            };
        }

        /// <inheritdoc />
        public async Task<AccountResponse> UpdateAccountAsync(int userId, int accountId, UpdateAccountRequest request)
        {
            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Id == accountId && a.UserId == userId);

            if (account == null)
            {
                return new AccountResponse { Success = false, Message = "Account not found" };
            }

            account.AccountName = request.AccountName;
            account.AccountType = request.AccountType;
            account.IsActive = request.IsActive;
            account.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new AccountResponse
            {
                Success = true,
                Message = "Account updated successfully",
                Account = MapToDto(account)
            };
        }

        /// <inheritdoc />
        public async Task<AccountResponse> DeleteAccountAsync(int userId, int accountId)
        {
            var account = await _context.Accounts
                .Include(a => a.Transactions)
                .FirstOrDefaultAsync(a => a.Id == accountId && a.UserId == userId);

            if (account == null)
            {
                return new AccountResponse { Success = false, Message = "Account not found" };
            }

            if (account.Transactions.Any())
            {
                return new AccountResponse 
                { 
                    Success = false, 
                    Message = "Cannot delete account with existing transactions. Set it as inactive instead." 
                };
            }

            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();

            return new AccountResponse
            {
                Success = true,
                Message = "Account deleted successfully"
            };
        }

        /// <summary>
        /// Maps an account to an account DTO.
        /// </summary>
        /// <param name="account">The account.</param>
        /// <returns>The account DTO.</returns>
        private AccountDto MapToDto(Account account)
        {
            return new AccountDto
            {
                Id = account.Id,
                AccountName = account.AccountName,
                AccountType = account.AccountType.ToString(),
                InitialBalance = account.InitialBalance,
                CurrentBalance = account.CurrentBalance,
                IsActive = account.IsActive,
                CreatedAt = account.CreatedAt
            };
        }
    }
}