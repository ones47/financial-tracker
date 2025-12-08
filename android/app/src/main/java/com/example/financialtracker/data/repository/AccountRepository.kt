package com.example.financialtracker.data.repository

import com.example.financialtracker.data.api.RetrofitClient
import com.example.financialtracker.data.model.AccountResponse
import com.example.financialtracker.data.model.CreateAccountRequest
import com.example.financialtracker.utils.Resource
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext

/**
 * The account repository.
 */
class AccountRepository {

    private val api = RetrofitClient.apiService

    /**
     * Gets all accounts for the user.
     *
     * @return The account response.
     */
    suspend fun getAccounts(): Resource<AccountResponse> {
        return withContext(Dispatchers.IO) {
            try {
                val response = api.getAccounts()

                if (response.isSuccessful && response.body() != null) {
                    val body = response.body()!!
                    if (body.success) {
                        Resource.Success(body)
                    } else {
                        Resource.Error(body.message)
                    }
                } else {
                    Resource.Error("Failed to fetch accounts: ${response.message()}")
                }
            } catch (e: Exception) {
                Resource.Error("Network error: ${e.localizedMessage}")
            }
        }
    }

    /**
     * Creates a new account.
     *
     * @param accountName The account name.
     * @param accountType The account type.
     * @param initialBalance The initial balance.
     * @return The account response.
     */
    suspend fun createAccount(accountName: String, accountType: String, initialBalance: Double): Resource<AccountResponse> {
        return withContext(Dispatchers.IO) {
            try {
                val response = api.createAccount(CreateAccountRequest(accountName, accountType, initialBalance))

                if (response.isSuccessful && response.body() != null) {
                    val body = response.body()!!
                    if (body.success) {
                        Resource.Success(body)
                    } else {
                        Resource.Error(body.message)
                    }
                } else {
                    Resource.Error("Failed to create account: ${response.message()}")
                }
            } catch (e: Exception) {
                Resource.Error("Network error: ${e.localizedMessage}")
            }
        }
    }
}
