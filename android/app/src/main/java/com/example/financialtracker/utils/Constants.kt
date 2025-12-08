package com.example.financialtracker.utils

/**
 * The constants used in the application.
 */
object Constants {
    /**
     * The base URL of the API.
     */
    const val BASE_URL = "http://10.0.2.2:5000/api/"

    /**
     * The name of the shared preferences.
     */
    const val PREFS_NAME = "FinancialTrackerPrefs"

    /**
     * The key for the auth token in shared preferences.
     */
    const val KEY_AUTH_TOKEN = "auth_token"

    /**
     * The key for the user ID in shared preferences.
     */
    const val KEY_USER_ID = "user_id"

    /**
     * The key for the username in shared preferences.
     */
    const val KEY_USERNAME = "username"

    /**
     * The key for the email in shared preferences.
     */
    const val KEY_EMAIL = "email"

    /**
     * The request code for adding an account.
     */
    const val REQUEST_ADD_ACCOUNT = 1001

    /**
     * The request code for adding a transaction.
     */
    const val REQUEST_ADD_TRANSACTION = 1002
}
