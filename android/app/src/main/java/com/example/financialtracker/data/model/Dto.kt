package com.example.financialtracker.data.model

import android.os.Parcelable
import kotlinx.parcelize.Parcelize

/**
 * The login request.
 *
 * @property email The email.
 * @property password The password.
 */
data class LoginRequest(
    val email: String,
    val password: String
)

/**
 * The register request.
 *
 * @property username The username.
 * @property email The email.
 * @property password The password.
 */
data class RegisterRequest(
    val username: String,
    val email: String,
    val password: String
)

/**
 * The authentication response.
 *
 * @property success Whether the response is successful.
 * @property message The message.
 * @property token The token.
 * @property user The user.
 */
data class AuthResponse(
    val success: Boolean,
    val message: String,
    val token: String?,
    val user: User?
)

/**
 * The user.
 *
 * @property id The ID.
 * @property username The username.
 * @property email The email.
 */
@Parcelize
data class User(
    val id: Int,
    val username: String,
    val email: String
) : Parcelable

/**
 * The create account request.
 *
 * @property accountName The account name.
 * @property accountType The account type.
 * @property initialBalance The initial balance.
 */
data class CreateAccountRequest(
    val accountName: String,
    val accountType: String,
    val initialBalance: Double
)

/**
 * The account response.
 *
 * @property success Whether the response is successful.
 * @property message The message.
 * @property account The account.
 * @property accounts The accounts.
 */
data class AccountResponse(
    val success: Boolean,
    val message: String,
    val account: Account?,
    val accounts: List<Account>?
)

/**
 * The account.
 *
 * @property id The ID.
 * @property accountName The account name.
 * @property accountType The account type.
 * @property initialBalance The initial balance.
 * @property currentBalance The current balance.
 * @property isActive Whether the account is active.
 * @property createdAt The created at date.
 */
@Parcelize
data class Account(
    val id: Int,
    val accountName: String,
    val accountType: String,
    val initialBalance: Double,
    val currentBalance: Double,
    val isActive: Boolean,
    val createdAt: String
) : Parcelable

/**
 * The create transaction request.
 *
 * @property accountId The account ID.
 * @property transactionType The transaction type.
 * @property amount The amount.
 * @property transactionDate The transaction date.
 * @property description The description.
 * @property labelId The label ID.
 * @property feeAmount The fee amount.
 */
data class CreateTransactionRequest(
    val accountId: Int,
    val transactionType: String,
    val amount: Double,
    val transactionDate: String,
    val description: String,
    val labelId: Int,
    val feeAmount: Double?
)

/**
 * The create transfer request.
 *
 * @property fromAccountId The from account ID.
 * @property toAccountId The to account ID.
 * @property amount The amount.
 * @property transactionDate The transaction date.
 * @property description The description.
 * @property feeAmount The fee amount.
 * @property feeFromAccountId The fee from account ID.
 */
data class CreateTransferRequest(
    val fromAccountId: Int,
    val toAccountId: Int,
    val amount: Double,
    val transactionDate: String,
    val description: String,
    val feeAmount: Double?,
    val feeFromAccountId: Int?
)

/**
 * The transaction response.
 *
 * @property success Whether the response is successful.
 * @property message The message.
 * @property transaction The transaction.
 * @property transactions The transactions.
 */
data class TransactionResponse(
    val success: Boolean,
    val message: String,
    val transaction: Transaction?,
    val transactions: List<Transaction>?
)

/**
 * The transaction.
 *
 * @property id The ID.
 * @property accountId The account ID.
 * @property accountName The account name.
 * @property transactionType The transaction type.
 * @property amount The amount.
 * @property transactionDate The transaction date.
 * @property description The description.
 * @property labelId The label ID.
 * @property labelName The label name.
 * @property labelColor The label color.
 * @property transferPairId The transfer pair ID.
 * @property createdAt The created at date.
 */
@Parcelize
data class Transaction(
    val id: Int,
    val accountId: Int,
    val accountName: String,
    val transactionType: String,
    val amount: Double,
    val transactionDate: String,
    val description: String,
    val labelId: Int,
    val labelName: String,
    val labelColor: String,
    val transferPairId: Int?,
    val createdAt: String
) : Parcelable

/**
 * The label response.
 *
 * @property success Whether the response is successful.
 * @property message The message.
 * @property labels The labels.
 */
data class LabelResponse(
    val success: Boolean,
    val message: String,
    val labels: List<Label>?
)

/**
 * The label.
 *
 * @property id The ID.
 * @property labelName The label name.
 * @property description The description.
 * @property iconName The icon name.
 * @property colorCode The color code.
 * @property isSystem Whether the label is a system label.
 */
@Parcelize
data class Label(
    val id: Int,
    val labelName: String,
    val description: String,
    val iconName: String,
    val colorCode: String,
    val isSystem: Boolean
) : Parcelable

/**
 * The dashboard response.
 *
 * @property success Whether the response is successful.
 * @property totalBalance The total balance.
 * @property totalIncome The total income.
 * @property totalExpenses The total expenses.
 * @property netPosition The net position.
 * @property accounts The accounts.
 * @property recentTransactions The recent transactions.
 */
data class DashboardResponse(
    val success: Boolean,
    val totalBalance: Double,
    val totalIncome: Double,
    val totalExpenses: Double,
    val netPosition: Double,
    val accounts: List<Account>?,
    val recentTransactions: List<Transaction>?
)
