package com.example.financialtracker

import android.app.Application
import com.example.financialtracker.data.api.RetrofitClient
import com.example.financialtracker.utils.PrefsManager

/**
 * The main application class.
 *
 * @property prefsManager The preferences manager.
 */
class FinancialTrackerApp : Application() {

    lateinit var prefsManager: PrefsManager
        private set

    /**
     * Called when the application is starting, before any other application objects have been created.
     */
    override fun onCreate() {
        super.onCreate()

        // Initialize PrefsManager
        prefsManager = PrefsManager(this)

        // Initialize Retrofit with PrefsManager
        RetrofitClient.initialize(prefsManager)
    }
}