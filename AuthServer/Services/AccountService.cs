using Microsoft.EntityFrameworkCore;
using AuthServer.Data;
using AuthServer.Models;

namespace AuthServer.Services
{
    public interface IAccountService
    {
        Task<AccountResponse> CreateAccountAsync(int userId, CreateAccountRequest request);
        Task<AccountResponse> GetAccountsAsync(int userId);
        Task<AccountResponse> GetAccountByIdAsync(int userId, int accountId);
        Task<AccountResponse> UpdateAccountAsync(int userId, int accountId, UpdateAccountRequest request);
        Task<AccountResponse> DeleteAccountAsync(int userId, int accountId);
    }

    public class AccountService : IAccountService
    {
        private readonly AppDbContext _context;

        public AccountService(AppDbContext context)
        {
            _context = context;
        }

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