using Microsoft.EntityFrameworkCore;
using AuthServer.Data;
using AuthServer.Models;

namespace AuthServer.Services
{
    /// <summary>
    /// The transaction service interface.
    /// </summary>
    public interface ITransactionService
    {
        /// <summary>
        /// Creates a new transaction.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="request">The request to create a transaction.</param>
        /// <returns>An asynchronous task that returns the transaction response.</returns>
        Task<TransactionResponse> CreateTransactionAsync(int userId, CreateTransactionRequest request);

        /// <summary>
        /// Creates a new transfer.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="request">The request to create a transfer.</param>
        /// <returns>An asynchronous task that returns the transaction response.</returns>
        Task<TransactionResponse> CreateTransferAsync(int userId, CreateTransferRequest request);

        /// <summary>
        /// Gets all transactions for the user.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="accountId">The account ID.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns>An asynchronous task that returns the transaction response.</returns>
        Task<TransactionResponse> GetTransactionsAsync(int userId, int? accountId = null, DateTime? startDate = null, DateTime? endDate = null);

        /// <summary>
        /// Deletes a transaction.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="transactionId">The transaction ID.</param>
        /// <returns>An asynchronous task that returns the transaction response.</returns>
        Task<TransactionResponse> DeleteTransactionAsync(int userId, int transactionId);

        /// <summary>
        /// Gets the dashboard.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <returns>An asynchronous task that returns the dashboard response.</returns>
        Task<DashboardResponse> GetDashboardAsync(int userId);
    }

    /// <summary>
    /// The transaction service.
    /// </summary>
    public class TransactionService : ITransactionService
    {
        private readonly AppDbContext _context;
        private const int TransferOutLabelId = 19;
        private const int TransferInLabelId = 20;
        private const int TransactionFeeLabelId = 17;

        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionService"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public TransactionService(AppDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public async Task<TransactionResponse> CreateTransactionAsync(int userId, CreateTransactionRequest request)
        {
            using var dbTransaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                var account = await _context.Accounts
                    .FirstOrDefaultAsync(a => a.Id == request.AccountId && a.UserId == userId);

                if (account == null)
                {
                    return new TransactionResponse { Success = false, Message = "Account not found" };
                }

                // Create main transaction
                var transaction = new Transaction
                {
                    UserId = userId,
                    AccountId = request.AccountId,
                    TransactionType = request.TransactionType,
                    Amount = request.Amount,
                    TransactionDate = request.TransactionDate,
                    Description = request.Description,
                    LabelId = request.LabelId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Transactions.Add(transaction);

                // Update account balance
                if (request.TransactionType == TransactionType.Credit)
                {
                    account.CurrentBalance += request.Amount;
                }
                else
                {
                    account.CurrentBalance -= request.Amount;
                }

                // Create fee transaction if provided
                if (request.FeeAmount.HasValue && request.FeeAmount.Value > 0)
                {
                    var feeTransaction = new Transaction
                    {
                        UserId = userId,
                        AccountId = request.AccountId,
                        TransactionType = TransactionType.Debit,
                        Amount = request.FeeAmount.Value,
                        TransactionDate = request.TransactionDate,
                        Description = $"Transaction fee for: {request.Description}",
                        LabelId = TransactionFeeLabelId,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };

                    _context.Transactions.Add(feeTransaction);
                    account.CurrentBalance -= request.FeeAmount.Value;
                }

                account.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return new TransactionResponse
                {
                    Success = true,
                    Message = "Transaction created successfully",
                    Transaction = await MapToDtoAsync(transaction)
                };
            }
            catch (Exception ex)
            {
                await dbTransaction.RollbackAsync();
                return new TransactionResponse { Success = false, Message = $"Error creating transaction: {ex.Message}" };
            }
        }

        /// <inheritdoc />
        public async Task<TransactionResponse> CreateTransferAsync(int userId, CreateTransferRequest request)
        {
            using var dbTransaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                if (request.FromAccountId == request.ToAccountId)
                {
                    return new TransactionResponse { Success = false, Message = "Cannot transfer to the same account" };
                }

                var fromAccount = await _context.Accounts
                    .FirstOrDefaultAsync(a => a.Id == request.FromAccountId && a.UserId == userId);

                var toAccount = await _context.Accounts
                    .FirstOrDefaultAsync(a => a.Id == request.ToAccountId && a.UserId == userId);

                if (fromAccount == null || toAccount == null)
                {
                    return new TransactionResponse { Success = false, Message = "One or both accounts not found" };
                }

                if (fromAccount.CurrentBalance < request.Amount)
                {
                    return new TransactionResponse { Success = false, Message = "Insufficient balance in source account" };
                }

                // Generate unique transfer pair ID
                var transferPairId = await GetNextTransferPairIdAsync();

                // Create debit transaction (money out)
                var debitTransaction = new Transaction
                {
                    UserId = userId,
                    AccountId = request.FromAccountId,
                    TransactionType = TransactionType.Debit,
                    Amount = request.Amount,
                    TransactionDate = request.TransactionDate,
                    Description = request.Description,
                    LabelId = TransferOutLabelId,
                    TransferPairId = transferPairId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                // Create credit transaction (money in)
                var creditTransaction = new Transaction
                {
                    UserId = userId,
                    AccountId = request.ToAccountId,
                    TransactionType = TransactionType.Credit,
                    Amount = request.Amount,
                    TransactionDate = request.TransactionDate,
                    Description = request.Description,
                    LabelId = TransferInLabelId,
                    TransferPairId = transferPairId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Transactions.AddRange(debitTransaction, creditTransaction);

                // Update account balances
                fromAccount.CurrentBalance -= request.Amount;
                toAccount.CurrentBalance += request.Amount;

                // Create fee transaction if provided
                if (request.FeeAmount.HasValue && request.FeeAmount.Value > 0)
                {
                    var feeAccountId = request.FeeFromAccountId ?? request.FromAccountId;
                    var feeAccount = await _context.Accounts
                        .FirstOrDefaultAsync(a => a.Id == feeAccountId && a.UserId == userId);

                    if (feeAccount != null)
                    {
                        var feeTransaction = new Transaction
                        {
                            UserId = userId,
                            AccountId = feeAccountId,
                            TransactionType = TransactionType.Debit,
                            Amount = request.FeeAmount.Value,
                            TransactionDate = request.TransactionDate,
                            Description = $"Transfer fee: {request.Description}",
                            LabelId = TransactionFeeLabelId,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };

                        _context.Transactions.Add(feeTransaction);
                        feeAccount.CurrentBalance -= request.FeeAmount.Value;
                        feeAccount.UpdatedAt = DateTime.UtcNow;
                    }
                }

                fromAccount.UpdatedAt = DateTime.UtcNow;
                toAccount.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return new TransactionResponse
                {
                    Success = true,
                    Message = "Transfer completed successfully"
                };
            }
            catch (Exception ex)
            {
                await dbTransaction.RollbackAsync();
                return new TransactionResponse { Success = false, Message = $"Error creating transfer: {ex.Message}" };
            }
        }

        /// <inheritdoc />
        public async Task<TransactionResponse> GetTransactionsAsync(int userId, int? accountId = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.Transactions
                .Include(t => t.Account)
                .Include(t => t.Label)
                .Where(t => t.UserId == userId);

            if (accountId.HasValue)
            {
                query = query.Where(t => t.AccountId == accountId.Value);
            }

            if (startDate.HasValue)
            {
                query = query.Where(t => t.TransactionDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(t => t.TransactionDate <= endDate.Value);
            }

            var transactions = await query
                .OrderByDescending(t => t.TransactionDate)
                .ThenByDescending(t => t.CreatedAt)
                .Take(100)
                .ToListAsync();

            return new TransactionResponse
            {
                Success = true,
                Message = "Transactions retrieved successfully",
                Transactions = transactions.Select(t => MapToDto(t)).ToList()
            };
        }

        /// <inheritdoc />
        public async Task<TransactionResponse> DeleteTransactionAsync(int userId, int transactionId)
        {
            using var dbTransaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                var transaction = await _context.Transactions
                    .Include(t => t.Account)
                    .FirstOrDefaultAsync(t => t.Id == transactionId && t.UserId == userId);

                if (transaction == null)
                {
                    return new TransactionResponse { Success = false, Message = "Transaction not found" };
                }

                // If it's part of a transfer, delete the paired transaction too
                if (transaction.TransferPairId.HasValue)
                {
                    var pairedTransaction = await _context.Transactions
                        .Include(t => t.Account)
                        .FirstOrDefaultAsync(t => t.TransferPairId == transaction.TransferPairId && 
                                                  t.Id != transaction.Id);

                    if (pairedTransaction != null)
                    {
                        // Reverse balance change for paired transaction
                        if (pairedTransaction.TransactionType == TransactionType.Credit)
                        {
                            pairedTransaction.Account.CurrentBalance -= pairedTransaction.Amount;
                        }
                        else
                        {
                            pairedTransaction.Account.CurrentBalance += pairedTransaction.Amount;
                        }

                        _context.Transactions.Remove(pairedTransaction);
                    }
                }

                // Reverse balance change
                if (transaction.TransactionType == TransactionType.Credit)
                {
                    transaction.Account.CurrentBalance -= transaction.Amount;
                }
                else
                {
                    transaction.Account.CurrentBalance += transaction.Amount;
                }

                transaction.Account.UpdatedAt = DateTime.UtcNow;
                _context.Transactions.Remove(transaction);

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return new TransactionResponse
                {
                    Success = true,
                    Message = "Transaction deleted successfully"
                };
            }
            catch (Exception ex)
            {
                await dbTransaction.RollbackAsync();
                return new TransactionResponse { Success = false, Message = $"Error deleting transaction: {ex.Message}" };
            }
        }

        /// <inheritdoc />
        public async Task<DashboardResponse> GetDashboardAsync(int userId)
        {
            var accounts = await _context.Accounts
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            var recentTransactions = await _context.Transactions
                .Include(t => t.Account)
                .Include(t => t.Label)
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.TransactionDate)
                .ThenByDescending(t => t.CreatedAt)
                .Take(10)
                .ToListAsync();

            // Calculate totals (excluding transfers)
            var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
            var income = await _context.Transactions
                .Where(t => t.UserId == userId && 
                           t.TransactionType == TransactionType.Credit && 
                           t.LabelId != TransferInLabelId &&
                           t.TransactionDate >= thirtyDaysAgo)
                .SumAsync(t => t.Amount);

            var expenses = await _context.Transactions
                .Where(t => t.UserId == userId && 
                           t.TransactionType == TransactionType.Debit && 
                           t.LabelId != TransferOutLabelId &&
                           t.TransactionDate >= thirtyDaysAgo)
                .SumAsync(t => t.Amount);

            return new DashboardResponse
            {
                Success = true,
                TotalBalance = accounts.Sum(a => a.CurrentBalance),
                TotalIncome = income,
                TotalExpenses = expenses,
                NetPosition = income - expenses,
                Accounts = accounts.Select(a => new AccountDto
                {
                    Id = a.Id,
                    AccountName = a.AccountName,
                    AccountType = a.AccountType.ToString(),
                    InitialBalance = a.InitialBalance,
                    CurrentBalance = a.CurrentBalance,
                    IsActive = a.IsActive,
                    CreatedAt = a.CreatedAt
                }).ToList(),
                RecentTransactions = recentTransactions.Select(t => MapToDto(t)).ToList()
            };
        }

        /// <summary>
        /// Gets the next transfer pair ID.
        /// </summary>
        /// <returns>An asynchronous task that returns the next transfer pair ID.</returns>
        private async Task<int> GetNextTransferPairIdAsync()
        {
            var maxId = await _context.Transactions
                .Where(t => t.TransferPairId.HasValue)
                .MaxAsync(t => (int?)t.TransferPairId) ?? 0;
            
            return maxId + 1;
        }

        /// <summary>
        /// Maps a transaction to a transaction DTO.
        /// </summary>
        /// <param name="transaction">The transaction.</param>
        /// <returns>An asynchronous task that returns the transaction DTO.</returns>
        private async Task<TransactionDto> MapToDtoAsync(Transaction transaction)
        {
            await _context.Entry(transaction)
                .Reference(t => t.Account)
                .LoadAsync();
            
            await _context.Entry(transaction)
                .Reference(t => t.Label)
                .LoadAsync();

            return MapToDto(transaction);
        }

        /// <summary>
        /// Maps a transaction to a transaction DTO.
        /// </summary>
        /// <param name="transaction">The transaction.</param>
        /// <returns>The transaction DTO.</returns>
        private TransactionDto MapToDto(Transaction transaction)
        {
            return new TransactionDto
            {
                Id = transaction.Id,
                AccountId = transaction.AccountId,
                AccountName = transaction.Account?.AccountName ?? "",
                TransactionType = transaction.TransactionType.ToString(),
                Amount = transaction.Amount,
                TransactionDate = transaction.TransactionDate,
                Description = transaction.Description,
                LabelId = transaction.LabelId,
                LabelName = transaction.Label?.LabelName ?? "",
                LabelColor = transaction.Label?.ColorCode ?? "",
                TransferPairId = transaction.TransferPairId,
                CreatedAt = transaction.CreatedAt
            };
        }
    }
}