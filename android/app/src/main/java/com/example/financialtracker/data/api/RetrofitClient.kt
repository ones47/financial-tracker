package com.example.financialtracker.data.api

import com.example.financialtracker.utils.Constants
import com.example.financialtracker.utils.PrefsManager
import okhttp3.Interceptor
import okhttp3.OkHttpClient
import okhttp3.logging.HttpLoggingInterceptor
import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory
import java.util.concurrent.TimeUnit

/**
 * The Retrofit client.
 */
object RetrofitClient {

    private var prefsManager: PrefsManager? = null

    /**
     * Initializes the Retrofit client.
     *
     * @param prefsManager The preferences manager.
     */
    fun initialize(prefsManager: PrefsManager) {
        this.prefsManager = prefsManager
    }

    private val authInterceptor = Interceptor { chain ->
        val token = prefsManager?.getAuthToken()
        val request = chain.request().newBuilder()

        if (!token.isNullOrEmpty()) {
            request.addHeader("Authorization", "Bearer $token")
        }

        chain.proceed(request.build())
    }

    private val loggingInterceptor = HttpLoggingInterceptor().apply {
        level = HttpLoggingInterceptor.Level.BODY
    }

    private val okHttpClient = OkHttpClient.Builder()
        .addInterceptor(authInterceptor)
        .addInterceptor(loggingInterceptor)
        .connectTimeout(30, TimeUnit.SECONDS)
        .readTimeout(30, TimeUnit.SECONDS)
        .writeTimeout(30, TimeUnit.SECONDS)
        .build()

    private val retrofit = Retrofit.Builder()
        .baseUrl(Constants.BASE_URL)
        .client(okHttpClient)
        .addConverterFactory(GsonConverterFactory.create())
        .build()

    /**
     * The API service.
     */
    val apiService: ApiService = retrofit.create(ApiService::class.java)
}