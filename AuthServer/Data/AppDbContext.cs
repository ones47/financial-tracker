using Microsoft.EntityFrameworkCore;
using AuthServer.Models;

namespace AuthServer.Data
{
    /// <summary>
    /// The application database context.
    /// </summary>
    public class AppDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppDbContext"/> class.
        /// </summary>
        /// <param name="options">The database context options.</param>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the users.
        /// </summary>
        public DbSet<User> Users { get; set; }

        /// <summary>
        /// Gets or sets the accounts.
        /// </summary>
        public DbSet<Account> Accounts { get; set; }

        /// <summary>
        /// Gets or sets the transaction labels.
        /// </summary>
        public DbSet<TransactionLabel> TransactionLabels { get; set; }

        /// <summary>
        /// Gets or sets the transactions.
        /// </summary>
        public DbSet<Transaction> Transactions { get; set; }

        /// <inheritdoc />
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Username).IsUnique();
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PasswordHash).IsRequired();
            });

            // Configure Account entity
            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.AccountName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.InitialBalance).HasColumnType("decimal(18,2)");
                entity.Property(e => e.CurrentBalance).HasColumnType("decimal(18,2)");
                
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure TransactionLabel entity
            modelBuilder.Entity<TransactionLabel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.LabelName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.IconName).HasMaxLength(50);
                entity.Property(e => e.ColorCode).HasMaxLength(7);
                
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Transaction entity
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Description).HasMaxLength(500);
                
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(e => e.Account)
                    .WithMany(a => a.Transactions)
                    .HasForeignKey(e => e.AccountId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                entity.HasOne(e => e.Label)
                    .WithMany(l => l.Transactions)
                    .HasForeignKey(e => e.LabelId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => e.TransactionDate);
                entity.HasIndex(e => e.TransferPairId);
            });

            // Seed system labels
            SeedSystemLabels(modelBuilder);
        }

        /// <summary>
        /// Seeds the system labels.
        /// </summary>
        /// <param name="modelBuilder">The model builder.</param>
        private void SeedSystemLabels(ModelBuilder modelBuilder)
        {
            var systemLabels = new List<TransactionLabel>
            {
                // Income labels
                new TransactionLabel { Id = 1, UserId = null, LabelName = "Salary", Description = "Monthly salary", IconName = "bi-wallet2", ColorCode = "#28a745", IsSystem = true },
                new TransactionLabel { Id = 2, UserId = null, LabelName = "Freelance", Description = "Freelance income", IconName = "bi-briefcase", ColorCode = "#20c997", IsSystem = true },
                new TransactionLabel { Id = 3, UserId = null, LabelName = "Business Income", Description = "Business revenue", IconName = "bi-shop", ColorCode = "#17a2b8", IsSystem = true },
                new TransactionLabel { Id = 4, UserId = null, LabelName = "Gift Received", Description = "Gifts and donations received", IconName = "bi-gift", ColorCode = "#6f42c1", IsSystem = true },
                new TransactionLabel { Id = 5, UserId = null, LabelName = "Refund", Description = "Refunds and reimbursements", IconName = "bi-arrow-return-left", ColorCode = "#fd7e14", IsSystem = true },
                
                // Expense labels
                new TransactionLabel { Id = 6, UserId = null, LabelName = "Food & Dining", Description = "Groceries and restaurants", IconName = "bi-cart", ColorCode = "#dc3545", IsSystem = true },
                new TransactionLabel { Id = 7, UserId = null, LabelName = "Transport", Description = "Travel and transportation", IconName = "bi-bus-front", ColorCode = "#ffc107", IsSystem = true },
                new TransactionLabel { Id = 8, UserId = null, LabelName = "Entertainment", Description = "Movies, games, hobbies", IconName = "bi-controller", ColorCode = "#e83e8c", IsSystem = true },
                new TransactionLabel { Id = 9, UserId = null, LabelName = "Shopping", Description = "Clothing and personal items", IconName = "bi-bag", ColorCode = "#6610f2", IsSystem = true },
                new TransactionLabel { Id = 10, UserId = null, LabelName = "Bills", Description = "Utilities and services", IconName = "bi-receipt", ColorCode = "#6c757d", IsSystem = true },
                new TransactionLabel { Id = 11, UserId = null, LabelName = "Rent", Description = "House rent and mortgage", IconName = "bi-house", ColorCode = "#343a40", IsSystem = true },
                new TransactionLabel { Id = 12, UserId = null, LabelName = "Medical", Description = "Healthcare expenses", IconName = "bi-heart-pulse", ColorCode = "#d63384", IsSystem = true },
                new TransactionLabel { Id = 13, UserId = null, LabelName = "Education", Description = "School and learning", IconName = "bi-book", ColorCode = "#0dcaf0", IsSystem = true },
                new TransactionLabel { Id = 14, UserId = null, LabelName = "Airtime", Description = "Mobile airtime and data", IconName = "bi-phone", ColorCode = "#198754", IsSystem = true },
                new TransactionLabel { Id = 15, UserId = null, LabelName = "Fuel", Description = "Vehicle fuel", IconName = "bi-fuel-pump", ColorCode = "#fd7e14", IsSystem = true },
                new TransactionLabel { Id = 16, UserId = null, LabelName = "Maintenance", Description = "Repairs and maintenance", IconName = "bi-tools", ColorCode = "#495057", IsSystem = true },
                new TransactionLabel { Id = 17, UserId = null, LabelName = "Transaction Fees", Description = "Bank and transaction charges", IconName = "bi-cash-coin", ColorCode = "#dc3545", IsSystem = true },
                new TransactionLabel { Id = 18, UserId = null, LabelName = "Other Expense", Description = "Miscellaneous expenses", IconName = "bi-three-dots", ColorCode = "#adb5bd", IsSystem = true },
                
                // Transfer labels
                new TransactionLabel { Id = 19, UserId = null, LabelName = "Transfer Out", Description = "Money transferred out", IconName = "bi-arrow-up-circle", ColorCode = "#0d6efd", IsSystem = true },
                new TransactionLabel { Id = 20, UserId = null, LabelName = "Transfer In", Description = "Money transferred in", IconName = "bi-arrow-down-circle", ColorCode = "#0d6efd", IsSystem = true }
            };

            modelBuilder.Entity<TransactionLabel>().HasData(systemLabels);
        }
    }
}