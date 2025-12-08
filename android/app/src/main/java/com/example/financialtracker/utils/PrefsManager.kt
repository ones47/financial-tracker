package com.example.financialtracker.utils

import android.content.Context
import android.content.SharedPreferences
import com.example.financialtracker.data.model.User

/**
 * The preferences manager.
 *
 * @property prefs The shared preferences.
 */
class PrefsManager(context: Context) {

    private val prefs: SharedPreferences = context.getSharedPreferences(
        Constants.PREFS_NAME,
        Context.MODE_PRIVATE
    )

    /**
     * Saves the auth token.
     *
     * @param token The auth token.
     */
    fun saveAuthToken(token: String) {
        prefs.edit().putString(Constants.KEY_AUTH_TOKEN, token).apply()
    }

    /**
     * Gets the auth token.
     *
     * @return The auth token.
     */
    fun getAuthToken(): String? {
        return prefs.getString(Constants.KEY_AUTH_TOKEN, null)
    }

    /**
     * Saves the user.
     *
     * @param user The user.
     */
    fun saveUser(user: User) {
        prefs.edit().apply {
            putInt(Constants.KEY_USER_ID, user.id)
            putString(Constants.KEY_USERNAME, user.username)
            putString(Constants.KEY_EMAIL, user.email)
            apply()
        }
    }

    /**
     * Gets the user.
     *
     * @return The user.
     */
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

    /**
     * Checks if the user is logged in.
     *
     * @return Whether the user is logged in.
     */
    fun isLoggedIn(): Boolean {
        return getAuthToken() != null && getUser() != null
    }

    /**
     * Clears the session.
     */
    fun clearSession() {
        prefs.edit().clear().apply()
    }
}
