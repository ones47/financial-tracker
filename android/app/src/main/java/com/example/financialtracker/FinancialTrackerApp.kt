package com.example.financialtracker

import android.app.Application
import com.example.financialtracker.data.api.RetrofitClient
import com.example.financialtracker.utils.PrefsManager

class FinancialTrackerApp : Application() {

    lateinit var prefsManager: PrefsManager
        private set

    override fun onCreate() {
        super.onCreate()

        // Initialize PrefsManager
        prefsManager = PrefsManager(this)

        // Initialize Retrofit with PrefsManager
        RetrofitClient.initialize(prefsManager)
    }
}