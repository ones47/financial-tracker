using System.Text.Json.Serialization;

namespace AuthServer.Models
{
    /// <summary>
    /// The account type.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum AccountType
    {
        /// <summary>
        /// Cash account.
        /// </summary>
        Cash,

        /// <summary>
        /// Bank account.
        /// </summary>
        Bank,

        /// <summary>
        /// Mobile money account.
        /// </summary>
        MobileMoney,

        /// <summary>
        /// SACCO account.
        /// </summary>
        SACCO,

        /// <summary>
        /// Other account.
        /// </summary>
        Other
    }

    /// <summary>
    /// The account.
    /// </summary>
    public class Account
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
        /// Gets or sets the account name.
        /// </summary>
        public string AccountName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the account type.
        /// </summary>
        public AccountType AccountType { get; set; }

        /// <summary>
        /// Gets or sets the initial balance.
        /// </summary>
        public decimal InitialBalance { get; set; }

        /// <summary>
        /// Gets or sets the current balance.
        /// </summary>
        public decimal CurrentBalance { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the account is active.
        /// </summary>
        public bool IsActive { get; set; } = true;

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
        /// Gets or sets the transactions.
        /// </summary>
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }

    /// <summary>
    /// The request to create an account.
    /// </summary>
    public class CreateAccountRequest
    {
        /// <summary>
        /// Gets or sets the account name.
        /// </summary>
        public string AccountName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the account type.
        /// </summary>
        public AccountType AccountType { get; set; }

        /// <summary>
        /// Gets or sets the initial balance.
        /// </summary>
        public decimal InitialBalance { get; set; }
    }

    /// <summary>
    /// The request to update an account.
    /// </summary>
    public class UpdateAccountRequest
    {
        /// <summary>
        /// Gets or sets the account name.
        /// </summary>
        public string AccountName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the account type.
        /// </summary>
        public AccountType AccountType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the account is active.
        /// </summary>
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// The account DTO.
    /// </summary>
    public class AccountDto
    {
        /// <summary>
        /// Gets or sets the ID.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the account name.
        /// </summary>
        public string AccountName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the account type.
        /// </summary>
        public string AccountType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the initial balance.
        /// </summary>
        public decimal InitialBalance { get; set; }

        /// <summary>
        /// Gets or sets the current balance.
        /// </summary>
        public decimal CurrentBalance { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the account is active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the created at date.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// The account response.
    /// </summary>
    public class AccountResponse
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
        /// Gets or sets the account.
        /// </summary>
        public AccountDto? Account { get; set; }

        /// <summary>
        /// Gets or sets the accounts.
        /// </summary>
        public List<AccountDto>? Accounts { get; set; }
    }
}