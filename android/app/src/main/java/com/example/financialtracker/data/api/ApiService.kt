package com.example.financialtracker.data.api

import com.example.financialtracker.data.model.*
import retrofit2.Response
import retrofit2.http.*

/**
 * The API service interface.
 */
interface ApiService {

    /**
     * Logs in a user.
     *
     * @param request The login request.
     * @return The authentication response.
     */
    @POST("auth/login")
    suspend fun login(@Body request: LoginRequest): Response<AuthResponse>

    /**
     * Registers a new user.
     *
     * @param request The register request.
     * @return The authentication response.
     */
    @POST("auth/register")
    suspend fun register(@Body request: RegisterRequest): Response<AuthResponse>

    /**
     * Gets all accounts for the user.
     *
     * @return The account response.
     */
    @GET("account")
    suspend fun getAccounts(): Response<AccountResponse>

    /**
     * Creates a new account.
     *
     * @param request The create account request.
     * @return The account response.
     */
    @POST("account")
    suspend fun createAccount(@Body request: CreateAccountRequest): Response<AccountResponse>

    /**
     * Gets an account by its ID.
     *
     * @param id The account ID.
     * @return The account response.
     */
    @GET("account/{id}")
    suspend fun getAccount(@Path("id") id: Int): Response<AccountResponse>

    /**
     * Deletes an account.
     *
     * @param id The account ID.
     * @return The account response.
     */
    @DELETE("account/{id}")
    suspend fun deleteAccount(@Path("id") id: Int): Response<AccountResponse>

    /**
     * Gets all transactions for the user.
     *
     * @param accountId The account ID.
     * @param startDate The start date.
     * @param endDate The end date.
     * @return The transaction response.
     */
    @GET("transaction")
    suspend fun getTransactions(
        @Query("accountId") accountId: Int? = null,
        @Query("startDate") startDate: String? = null,
        @Query("endDate") endDate: String? = null
    ): Response<TransactionResponse>

    /**
     * Creates a new transaction.
     *
     * @param request The create transaction request.
     * @return The transaction response.
     */
    @POST("transaction")
    suspend fun createTransaction(@Body request: CreateTransactionRequest): Response<TransactionResponse>

    /**
     * Creates a new transfer.
     *
     * @param request The create transfer request.
     * @return The transaction response.
     */
    @POST("transaction/transfer")
    suspend fun createTransfer(@Body request: CreateTransferRequest): Response<TransactionResponse>

    /**
     * Deletes a transaction.
     *
     * @param id The transaction ID.
     * @return The transaction response.
     */
    @DELETE("transaction/{id}")
    suspend fun deleteTransaction(@Path("id") id: Int): Response<TransactionResponse>

    /**
     * Gets the dashboard.
     *
     * @return The dashboard response.
     */
    @GET("transaction/dashboard")
    suspend fun getDashboard(): Response<DashboardResponse>

    /**
     * Gets all labels for the user.
     *
     * @return The label response.
     */
    @GET("label")
    suspend fun getLabels(): Response<LabelResponse>
}