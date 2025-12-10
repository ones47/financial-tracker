package com.example.financialtracker.data.repository

import com.example.financialtracker.data.api.RetrofitClient
import com.example.financialtracker.data.model.*
import com.example.financialtracker.utils.Resource
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext

class AccountRepository {

    private val api = RetrofitClient.apiService

    suspend fun getAccounts(): Resource<List<Account>> {
        return withContext(Dispatchers.IO) {
            try {
                val response = api.getAccounts()

                if (response.isSuccessful && response.body() != null) {
                    val body = response.body()!!
                    if (body.success && body.accounts != null) {
                        Resource.Success(body.accounts)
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

    suspend fun createAccount(
        accountName: String,
        accountType: String,
        initialBalance: Double
    ): Resource<Account> {
        return withContext(Dispatchers.IO) {
            try {
                val request = CreateAccountRequest(accountName, accountType, initialBalance)
                val response = api.createAccount(request)

                if (response.isSuccessful && response.body() != null) {
                    val body = response.body()!!
                    if (body.success && body.account != null) {
                        Resource.Success(body.account)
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

    suspend fun getDashboard(): Resource<DashboardResponse> {
        return withContext(Dispatchers.IO) {
            try {
                val response = api.getDashboard()

                if (response.isSuccessful && response.body() != null) {
                    val body = response.body()!!
                    if (body.success) {
                        Resource.Success(body)
                    } else {
                        Resource.Error("Failed to load dashboard")
                    }
                } else {
                    Resource.Error("Failed to load dashboard: ${response.message()}")
                }
            } catch (e: Exception) {
                Resource.Error("Network error: ${e.localizedMessage}")
            }
        }
    }
}