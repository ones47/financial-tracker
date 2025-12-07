package com.example.financialtracker.data.model

import android.os.Parcelable
import kotlinx.parcelize.Parcelize

// Auth Models
data class LoginRequest(
    val email: String,
    val password: String
)

data class RegisterRequest(
    val username: String,
    val email: String,
    val password: String
)

data class AuthResponse(
    val success: Boolean,
    val message: String,
    val token: String?,
    val user: User?
)

@Parcelize
data class User(
    val id: Int,
    val username: String,
    val email: String
) : Parcelable

// Account Models
data class CreateAccountRequest(
    val accountName: String,
    val accountType: String,
    val initialBalance: Double
)

data class AccountResponse(
    val success: Boolean,
    val message: String,
    val account: Account?,
    val accounts: List<Account>?
)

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

// Transaction Models
data class CreateTransactionRequest(
    val accountId: Int,
    val transactionType: String,
    val amount: Double,
    val transactionDate: String,
    val description: String,
    val labelId: Int,
    val feeAmount: Double?
)

data class CreateTransferRequest(
    val fromAccountId: Int,
    val toAccountId: Int,
    val amount: Double,
    val transactionDate: String,
    val description: String,
    val feeAmount: Double?,
    val feeFromAccountId: Int?
)

data class TransactionResponse(
    val success: Boolean,
    val message: String,
    val transaction: Transaction?,
    val transactions: List<Transaction>?
)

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

// Label Models
data class LabelResponse(
    val success: Boolean,
    val message: String,
    val labels: List<Label>?
)

@Parcelize
data class Label(
    val id: Int,
    val labelName: String,
    val description: String,
    val iconName: String,
    val colorCode: String,
    val isSystem: Boolean
) : Parcelable

// Dashboard Models
data class DashboardResponse(
    val success: Boolean,
    val totalBalance: Double,
    val totalIncome: Double,
    val totalExpenses: Double,
    val netPosition: Double,
    val accounts: List<Account>?,
    val recentTransactions: List<Transaction>?
)