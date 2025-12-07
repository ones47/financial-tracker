package com.example.financialtracker.utils

object Constants {
    // IMPORTANT: Change this to your computer's IP address
    // Find it by running: ip addr show or ifconfig
    // For emulator: use 10.0.2.2
    // For physical device: use your computer's local IP (e.g., 192.168.1.100)
    const val BASE_URL = "http://10.0.2.2:5000/api/"

    // SharedPreferences keys
    const val PREFS_NAME = "FinancialTrackerPrefs"
    const val KEY_AUTH_TOKEN = "auth_token"
    const val KEY_USER_ID = "user_id"
    const val KEY_USERNAME = "username"
    const val KEY_EMAIL = "email"

    // Request codes
    const val REQUEST_ADD_ACCOUNT = 1001
    const val REQUEST_ADD_TRANSACTION = 1002
}