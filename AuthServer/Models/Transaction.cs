using System.Text.Json.Serialization;

namespace AuthServer.Models
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TransactionType
    {
        Credit,  // Money In
        Debit    // Money Out
    }

    public class Transaction
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int AccountId { get; set; }
        public TransactionType TransactionType { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public int LabelId { get; set; }
        public int? TransferPairId { get; set; }  // Links transfer transactions
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public User User { get; set; } = null!;
        public Account Account { get; set; } = null!;
        public TransactionLabel Label { get; set; } = null!;
    }

    public class CreateTransactionRequest
    {
        public int AccountId { get; set; }
        public TransactionType TransactionType { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public int LabelId { get; set; }
        public decimal? FeeAmount { get; set; }  // Optional transaction fee
    }

    public class CreateTransferRequest
    {
        public int FromAccountId { get; set; }
        public int ToAccountId { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal? FeeAmount { get; set; }
        public int? FeeFromAccountId { get; set; }  // Which account pays the fee
    }

    public class TransactionDto
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public string AccountName { get; set; } = string.Empty;
        public string TransactionType { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public int LabelId { get; set; }
        public string LabelName { get; set; } = string.Empty;
        public string LabelColor { get; set; } = string.Empty;
        public int? TransferPairId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class TransactionResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public TransactionDto? Transaction { get; set; }
        public List<TransactionDto>? Transactions { get; set; }
    }

    public class DashboardResponse
    {
        public bool Success { get; set; }
        public decimal TotalBalance { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetPosition { get; set; }
        public List<AccountDto>? Accounts { get; set; }
        public List<TransactionDto>? RecentTransactions { get; set; }
    }
}