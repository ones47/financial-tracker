package com.example.financialtracker.data.repository

import com.example.financialtracker.data.api.RetrofitClient
import com.example.financialtracker.data.model.CreateTransactionRequest
import com.example.financialtracker.data.model.DashboardResponse
import com.example.financialtracker.data.model.TransactionResponse
import com.example.financialtracker.utils.Resource
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext

/**
 * The transaction repository.
 */
class TransactionRepository {

    private val api = RetrofitClient.apiService

    /**
     * Gets all transactions for the user.
     *
     * @return The transaction response.
     */
    suspend fun getTransactions(): Resource<TransactionResponse> {
        return withContext(Dispatchers.IO) {
            try {
                val response = api.getTransactions()

                if (response.isSuccessful && response.body() != null) {
                    val body = response.body()!!
                    if (body.success) {
                        Resource.Success(body)
                    } else {
                        Resource.Error(body.message)
                    }
                } else {
                    Resource.Error("Failed to fetch transactions: ${response.message()}")
                }
            } catch (e: Exception) {
                Resource.Error("Network error: ${e.localizedMessage}")
            }
        }
    }

    /**
     * Creates a new transaction.
     *
     * @param accountId The account ID.
     * @param transactionType The transaction type.
     * @param amount The amount.
     * @param transactionDate The transaction date.
     * @param description The description.
     * @param labelId The label ID.
     * @param feeAmount The fee amount.
     * @return The transaction response.
     */
    suspend fun createTransaction(
        accountId: Int,
        transactionType: String,
        amount: Double,
        transactionDate: String,
        description: String,
        labelId: Int,
        feeAmount: Double?
    ): Resource<TransactionResponse> {
        return withContext(Dispatchers.IO) {
            try {
                val response = api.createTransaction(
                    CreateTransactionRequest(
                        accountId,
                        transactionType,
                        amount,
                        transactionDate,
                        description,
                        labelId,
                        feeAmount
                    )
                )

                if (response.isSuccessful && response.body() != null) {
                    val body = response.body()!!
                    if (body.success) {
                        Resource.Success(body)
                    } else {
                        Resource.Error(body.message)
                    }
                } else {
                    Resource.Error("Failed to create transaction: ${response.message()}")
                }
            } catch (e: Exception) {
                Resource.Error("Network error: ${e.localizedMessage}")
            }
        }
    }

    /**
     * Gets the dashboard data.
     *
     * @return The dashboard response.
     */
    suspend fun getDashboard(): Resource<DashboardResponse> {
        return withContext(Dispatchers.IO) {
            try {
                val response = api.getDashboard()

                if (response.isSuccessful && response.body() != null) {
                    val body = response.body()!!
                    if (body.success) {
                        Resource.Success(body)
                    } else {
                        Resource.Error("Failed to fetch dashboard: ${response.message()}")
                    }
                } else {
                    Resource.Error("Failed to fetch dashboard: ${response.message()}")
                }
            } catch (e: Exception) {
                Resource.Error("Network error: ${e.localizedMessage}")
            }
        }
    }
}
