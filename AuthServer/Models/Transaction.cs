using System.Text.Json.Serialization;

namespace AuthServer.Models
{
    /// <summary>
    /// The transaction type.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TransactionType
    {
        /// <summary>
        /// Money in.
        /// </summary>
        Credit,

        /// <summary>
        /// Money out.
        /// </summary>
        Debit
    }

    /// <summary>
    /// The transaction.
    /// </summary>
    public class Transaction
    {
        /// <summary>
        /// Gets or sets the ID.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the user ID.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the account ID.
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// Gets or sets the transaction type.
        /// </summary>
        public TransactionType TransactionType { get; set; }

        /// <summary>
        /// Gets or sets the amount.
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Gets or sets the transaction date.
        /// </summary>
        public DateTime TransactionDate { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the label ID.
        /// </summary>
        public int LabelId { get; set; }

        /// <summary>
        /// Gets or sets the transfer pair ID.
        /// </summary>
        public int? TransferPairId { get; set; }

        /// <summary>
        /// Gets or sets the created at date.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the updated at date.
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the user.
        /// </summary>
        public User User { get; set; } = null!;

        /// <summary>
        /// Gets or sets the account.
        /// </summary>
        public Account Account { get; set; } = null!;

        /// <summary>
        /// Gets or sets the label.
        /// </summary>
        public TransactionLabel Label { get; set; } = null!;
    }

    /// <summary>
    /// The request to create a transaction.
    /// </summary>
    public class CreateTransactionRequest
    {
        /// <summary>
        /// Gets or sets the account ID.
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// Gets or sets the transaction type.
        /// </summary>
        public TransactionType TransactionType { get; set; }

        /// <summary>
        /// Gets or sets the amount.
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Gets or sets the transaction date.
        /// </summary>
        public DateTime TransactionDate { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the label ID.
        /// </summary>
        public int LabelId { get; set; }

        /// <summary>
        /// Gets or sets the fee amount.
        /// </summary>
        public decimal? FeeAmount { get; set; }
    }

    /// <summary>
    /// The request to create a transfer.
    /// </summary>
    public class CreateTransferRequest
    {
        /// <summary>
        /// Gets or sets the from account ID.
        /// </summary>
        public int FromAccountId { get; set; }

        /// <summary>
        /// Gets or sets the to account ID.
        /// </summary>
        public int ToAccountId { get; set; }

        /// <summary>
        /// Gets or sets the amount.
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Gets or sets the transaction date.
        /// </summary>
        public DateTime TransactionDate { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the fee amount.
        /// </summary>
        public decimal? FeeAmount { get; set; }

        /// <summary>
        /// Gets or sets the fee from account ID.
        /// </summary>
        public int? FeeFromAccountId { get; set; }
    }

    /// <summary>
    /// The transaction DTO.
    /// </summary>
    public class TransactionDto
    {
        /// <summary>
        /// Gets or sets the ID.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the account ID.
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// Gets or sets the account name.
        /// </summary>
        public string AccountName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the transaction type.
        /// </summary>
        public string TransactionType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the amount.
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Gets or sets the transaction date.
        /// </summary>
        public DateTime TransactionDate { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the label ID.
        /// </summary>
        public int LabelId { get; set; }

        /// <summary>
        /// Gets or sets the label name.
        /// </summary>
        public string LabelName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the label color.
        /// </summary>
        public string LabelColor { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the transfer pair ID.
        /// </summary>
        public int? TransferPairId { get; set; }

        /// <summary>
        /// Gets or sets the created at date.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// The transaction response.
    /// </summary>
    public class TransactionResponse
    {
        /// <summary>
        /// Gets or sets a value indicating whether the response is successful.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the transaction.
        /// </summary>
        public TransactionDto? Transaction { get; set; }

        /// <summary>
        /// Gets or sets the transactions.
        /// </summary>
        public List<TransactionDto>? Transactions { get; set; }
    }

    /// <summary>
    /// The dashboard response.
    /// </summary>
    public class DashboardResponse
    {
        /// <summary>
        /// Gets or sets a value indicating whether the response is successful.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Gets or sets the total balance.
        /// </summary>
        public decimal TotalBalance { get; set; }

        /// <summary>
        /// Gets or sets the total income.
        /// </summary>
        public decimal TotalIncome { get; set; }

        /// <summary>
        /// Gets or sets the total expenses.
        /// </summary>
        public decimal TotalExpenses { get; set; }

        /// <summary>
        /// Gets or sets the net position.
        /// </summary>
        public decimal NetPosition { get; set; }

        /// <summary>
        /// Gets or sets the accounts.
        /// </summary>
        public List<AccountDto>? Accounts { get; set; }

        /// <summary>
        /// Gets or sets the recent transactions.
        /// </summary>
        public List<TransactionDto>? RecentTransactions { get; set; }
    }
}