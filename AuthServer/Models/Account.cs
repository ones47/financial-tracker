using System.Text.Json.Serialization;

namespace AuthServer.Models
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum AccountType
    {
        Cash,
        Bank,
        MobileMoney,
        SACCO,
        Other
    }

    public class Account
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string AccountName { get; set; } = string.Empty;
        public AccountType AccountType { get; set; }
        public decimal InitialBalance { get; set; }
        public decimal CurrentBalance { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public User User { get; set; } = null!;
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }

    public class CreateAccountRequest
    {
        public string AccountName { get; set; } = string.Empty;
        public AccountType AccountType { get; set; }
        public decimal InitialBalance { get; set; }
    }

    public class UpdateAccountRequest
    {
        public string AccountName { get; set; } = string.Empty;
        public AccountType AccountType { get; set; }
        public bool IsActive { get; set; }
    }

    public class AccountDto
    {
        public int Id { get; set; }
        public string AccountName { get; set; } = string.Empty;
        public string AccountType { get; set; } = string.Empty;
        public decimal InitialBalance { get; set; }
        public decimal CurrentBalance { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AccountResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public AccountDto? Account { get; set; }
        public List<AccountDto>? Accounts { get; set; }
    }
}