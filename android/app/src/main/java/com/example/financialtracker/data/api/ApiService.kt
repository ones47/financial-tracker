package com.example.financialtracker.data.api

import com.example.financialtracker.data.model.*
import retrofit2.Response
import retrofit2.http.*

interface ApiService {

    // Auth endpoints
    @POST("auth/login")
    suspend fun login(@Body request: LoginRequest): Response<AuthResponse>

    @POST("auth/register")
    suspend fun register(@Body request: RegisterRequest): Response<AuthResponse>

    // Account endpoints
    @GET("account")
    suspend fun getAccounts(): Response<AccountResponse>

    @POST("account")
    suspend fun createAccount(@Body request: CreateAccountRequest): Response<AccountResponse>

    @GET("account/{id}")
    suspend fun getAccount(@Path("id") id: Int): Response<AccountResponse>

    @DELETE("account/{id}")
    suspend fun deleteAccount(@Path("id") id: Int): Response<AccountResponse>

    // Transaction endpoints
    @GET("transaction")
    suspend fun getTransactions(
        @Query("accountId") accountId: Int? = null,
        @Query("startDate") startDate: String? = null,
        @Query("endDate") endDate: String? = null
    ): Response<TransactionResponse>

    @POST("transaction")
    suspend fun createTransaction(@Body request: CreateTransactionRequest): Response<TransactionResponse>

    @POST("transaction/transfer")
    suspend fun createTransfer(@Body request: CreateTransferRequest): Response<TransactionResponse>

    @DELETE("transaction/{id}")
    suspend fun deleteTransaction(@Path("id") id: Int): Response<TransactionResponse>

    @GET("transaction/dashboard")
    suspend fun getDashboard(): Response<DashboardResponse>

    // Label endpoints
    @GET("label")
    suspend fun getLabels(): Response<LabelResponse>
}