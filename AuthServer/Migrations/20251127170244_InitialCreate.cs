using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AuthServer.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Username = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Accounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    AccountName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    AccountType = table.Column<int>(type: "integer", nullable: false),
                    InitialBalance = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    CurrentBalance = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Accounts_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TransactionLabels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: true),
                    LabelName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    IconName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ColorCode = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    IsSystem = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionLabels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransactionLabels_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    AccountId = table.Column<int>(type: "integer", nullable: false),
                    TransactionType = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    LabelId = table.Column<int>(type: "integer", nullable: false),
                    TransferPairId = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Transactions_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_TransactionLabels_LabelId",
                        column: x => x.LabelId,
                        principalTable: "TransactionLabels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "TransactionLabels",
                columns: new[] { "Id", "ColorCode", "CreatedAt", "Description", "IconName", "IsSystem", "LabelName", "UserId" },
                values: new object[,]
                {
                    { 1, "#28a745", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(186), "Monthly salary", "bi-wallet2", true, "Salary", null },
                    { 2, "#20c997", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(194), "Freelance income", "bi-briefcase", true, "Freelance", null },
                    { 3, "#17a2b8", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(196), "Business revenue", "bi-shop", true, "Business Income", null },
                    { 4, "#6f42c1", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(198), "Gifts and donations received", "bi-gift", true, "Gift Received", null },
                    { 5, "#fd7e14", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(200), "Refunds and reimbursements", "bi-arrow-return-left", true, "Refund", null },
                    { 6, "#dc3545", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(204), "Groceries and restaurants", "bi-cart", true, "Food & Dining", null },
                    { 7, "#ffc107", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(205), "Travel and transportation", "bi-bus-front", true, "Transport", null },
                    { 8, "#e83e8c", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(207), "Movies, games, hobbies", "bi-controller", true, "Entertainment", null },
                    { 9, "#6610f2", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(209), "Clothing and personal items", "bi-bag", true, "Shopping", null },
                    { 10, "#6c757d", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(211), "Utilities and services", "bi-receipt", true, "Bills", null },
                    { 11, "#343a40", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(213), "House rent and mortgage", "bi-house", true, "Rent", null },
                    { 12, "#d63384", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(214), "Healthcare expenses", "bi-heart-pulse", true, "Medical", null },
                    { 13, "#0dcaf0", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(216), "School and learning", "bi-book", true, "Education", null },
                    { 14, "#198754", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(217), "Mobile airtime and data", "bi-phone", true, "Airtime", null },
                    { 15, "#fd7e14", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(219), "Vehicle fuel", "bi-fuel-pump", true, "Fuel", null },
                    { 16, "#495057", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(221), "Repairs and maintenance", "bi-tools", true, "Maintenance", null },
                    { 17, "#dc3545", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(222), "Bank and transaction charges", "bi-cash-coin", true, "Transaction Fees", null },
                    { 18, "#adb5bd", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(225), "Miscellaneous expenses", "bi-three-dots", true, "Other Expense", null },
                    { 19, "#0d6efd", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(226), "Money transferred out", "bi-arrow-up-circle", true, "Transfer Out", null },
                    { 20, "#0d6efd", new DateTime(2025, 11, 27, 17, 2, 42, 978, DateTimeKind.Utc).AddTicks(228), "Money transferred in", "bi-arrow-down-circle", true, "Transfer In", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_UserId",
                table: "Accounts",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionLabels_UserId",
                table: "TransactionLabels",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_AccountId",
                table: "Transactions",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_LabelId",
                table: "Transactions",
                column: "LabelId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_TransactionDate",
                table: "Transactions",
                column: "TransactionDate");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_TransferPairId",
                table: "Transactions",
                column: "TransferPairId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_UserId",
                table: "Transactions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropTable(
                name: "Accounts");

            migrationBuilder.DropTable(
                name: "TransactionLabels");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
