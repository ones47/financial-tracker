package com.example.financialtracker.utils

import android.content.Context
import android.content.SharedPreferences
import com.example.financialtracker.data.model.User

class PrefsManager(context: Context) {

    private val prefs: SharedPreferences = context.getSharedPreferences(
        Constants.PREFS_NAME,
        Context.MODE_PRIVATE
    )

    fun saveAuthToken(token: String) {
        prefs.edit().putString(Constants.KEY_AUTH_TOKEN, token).apply()
    }

    fun getAuthToken(): String? {
        return prefs.getString(Constants.KEY_AUTH_TOKEN, null)
    }

    fun saveUser(user: User) {
        prefs.edit().apply {
            putInt(Constants.KEY_USER_ID, user.id)
            putString(Constants.KEY_USERNAME, user.username)
            putString(Constants.KEY_EMAIL, user.email)
            apply()
        }
    }

    fun getUser(): User? {
        val id = prefs.getInt(Constants.KEY_USER_ID, -1)
        val username = prefs.getString(Constants.KEY_USERNAME, null)
        val email = prefs.getString(Constants.KEY_EMAIL, null)

        return if (id != -1 && username != null && email != null) {
            User(id, username, email)
        } else {
            null
        }
    }

    fun isLoggedIn(): Boolean {
        return getAuthToken() != null && getUser() != null
    }

    fun clearSession() {
        prefs.edit().clear().apply()
    }
}