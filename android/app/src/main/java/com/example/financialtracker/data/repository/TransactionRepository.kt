package com.example.financialtracker.data.repository

import com.example.financialtracker.data.api.RetrofitClient
import com.example.financialtracker.data.model.*
import com.example.financialtracker.utils.Resource
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext

class TransactionRepository {

    private val api = RetrofitClient.apiService

    suspend fun getTransactions(): Resource<List<Transaction>> {
        return withContext(Dispatchers.IO) {
            try {
                val response = api.getTransactions()

                if (response.isSuccessful && response.body() != null) {
                    val body = response.body()!!
                    if (body.success && body.transactions != null) {
                        Resource.Success(body.transactions)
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

    suspend fun createTransaction(
        accountId: Int,
        transactionType: String,
        amount: Double,
        transactionDate: String,
        description: String,
        labelId: Int,
        feeAmount: Double?
    ): Resource<Transaction> {
        return withContext(Dispatchers.IO) {
            try {
                val request = CreateTransactionRequest(
                    accountId, transactionType, amount, transactionDate,
                    description, labelId, feeAmount
                )
                val response = api.createTransaction(request)

                if (response.isSuccessful && response.body() != null) {
                    val body = response.body()!!
                    if (body.success && body.transaction != null) {
                        Resource.Success(body.transaction)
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

    suspend fun createTransfer(
        fromAccountId: Int,
        toAccountId: Int,
        amount: Double,
        transactionDate: String,
        description: String,
        feeAmount: Double?,
        feeFromAccountId: Int?
    ): Resource<String> {
        return withContext(Dispatchers.IO) {
            try {
                val request = CreateTransferRequest(
                    fromAccountId, toAccountId, amount, transactionDate,
                    description, feeAmount, feeFromAccountId
                )
                val response = api.createTransfer(request)

                if (response.isSuccessful && response.body() != null) {
                    val body = response.body()!!
                    if (body.success) {
                        Resource.Success(body.message)
                    } else {
                        Resource.Error(body.message)
                    }
                } else {
                    Resource.Error("Failed to create transfer: ${response.message()}")
                }
            } catch (e: Exception) {
                Resource.Error("Network error: ${e.localizedMessage}")
            }
        }
    }

    suspend fun getLabels(): Resource<List<Label>> {
        return withContext(Dispatchers.IO) {
            try {
                val response = api.getLabels()

                if (response.isSuccessful && response.body() != null) {
                    val body = response.body()!!
                    if (body.success && body.labels != null) {
                        Resource.Success(body.labels)
                    } else {
                        Resource.Error(body.message)
                    }
                } else {
                    Resource.Error("Failed to fetch labels: ${response.message()}")
                }
            } catch (e: Exception) {
                Resource.Error("Network error: ${e.localizedMessage}")
            }
        }
    }
}