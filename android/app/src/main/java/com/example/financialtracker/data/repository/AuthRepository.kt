package com.example.financialtracker.data.repository

import com.example.financialtracker.data.api.RetrofitClient
import com.example.financialtracker.data.model.LoginRequest
import com.example.financialtracker.data.model.RegisterRequest
import com.example.financialtracker.data.model.AuthResponse
import com.example.financialtracker.utils.Resource
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext

/**
 * The authentication repository.
 */
class AuthRepository {

    private val api = RetrofitClient.apiService

    /**
     * Logs in a user.
     *
     * @param email The email.
     * @param password The password.
     * @return The authentication response.
     */
    suspend fun login(email: String, password: String): Resource<AuthResponse> {
        return withContext(Dispatchers.IO) {
            try {
                val response = api.login(LoginRequest(email, password))

                if (response.isSuccessful && response.body() != null) {
                    val body = response.body()!!
                    if (body.success) {
                        Resource.Success(body)
                    } else {
                        Resource.Error(body.message)
                    }
                } else {
                    Resource.Error("Login failed: ${response.message()}")
                }
            } catch (e: Exception) {
                Resource.Error("Network error: ${e.localizedMessage}")
            }
        }
    }

    /**
     * Registers a new user.
     *
     * @param username The username.
     * @param email The email.
     * @param password The password.
     * @return The authentication response.
     */
    suspend fun register(username: String, email: String, password: String): Resource<AuthResponse> {
        return withContext(Dispatchers.IO) {
            try {
                val response = api.register(RegisterRequest(username, email, password))

                if (response.isSuccessful && response.body() != null) {
                    val body = response.body()!!
                    if (body.success) {
                        Resource.Success(body)
                    } else {
                        Resource.Error(body.message)
                    }
                } else {
                    Resource.Error("Registration failed: ${response.message()}")
                }
            } catch (e: Exception) {
                Resource.Error("Network error: ${e.localizedMessage}")
            }
        }
    }
}