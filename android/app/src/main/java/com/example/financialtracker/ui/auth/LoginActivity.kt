package com.example.financialtracker.ui.auth

import android.content.Intent
import android.os.Bundle
import android.view.View
import android.widget.Toast
import androidx.appcompat.app.AppCompatActivity
import androidx.lifecycle.lifecycleScope
import com.example.financialtracker.FinancialTrackerApp
import com.example.financialtracker.databinding.ActivityLoginBinding
import com.example.financialtracker.data.repository.AuthRepository
import com.example.financialtracker.ui.main.MainActivity
import com.example.financialtracker.utils.Resource
import kotlinx.coroutines.launch

/**
 * The login activity.
 */
class LoginActivity : AppCompatActivity() {

    private lateinit var binding: ActivityLoginBinding
    private lateinit var authRepository: AuthRepository
    private lateinit var prefsManager: com.example.financialtracker.utils.PrefsManager

    /**
     * Called when the activity is starting.
     *
     * @param savedInstanceState If the activity is being re-initialized after previously being shut down then this Bundle contains the data it most recently supplied in onSaveInstanceState(Bundle). Note: Otherwise it is null.
     */
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        binding = ActivityLoginBinding.inflate(layoutInflater)
        setContentView(binding.root)

        prefsManager = (application as FinancialTrackerApp).prefsManager
        authRepository = AuthRepository()

        // Check if already logged in
        if (prefsManager.isLoggedIn()) {
            navigateToMain()
            return
        }

        setupClickListeners()
    }

    /**
     * Sets up the click listeners.
     */
    private fun setupClickListeners() {
        binding.btnLogin.setOnClickListener {
            val email = binding.etEmail.text.toString().trim()
            val password = binding.etPassword.text.toString().trim()

            if (validateInput(email, password)) {
                performLogin(email, password)
            }
        }

        binding.tvRegister.setOnClickListener {
            startActivity(Intent(this, RegisterActivity::class.java))
        }
    }

    /**
     * Validates the input.
     *
     * @param email The email.
     * @param password The password.
     * @return Whether the input is valid.
     */
    private fun validateInput(email: String, password: String): Boolean {
        if (email.isEmpty()) {
            binding.etEmail.error = "Email is required"
            return false
        }

        if (!android.util.Patterns.EMAIL_ADDRESS.matcher(email).matches()) {
            binding.etEmail.error = "Invalid email format"
            return false
        }

        if (password.isEmpty()) {
            binding.etPassword.error = "Password is required"
            return false
        }

        return true
    }

    /**
     * Performs the login.
     *
     * @param email The email.
     * @param password The password.
     */
    private fun performLogin(email: String, password: String) {
        showLoading(true)

        lifecycleScope.launch {
            when (val result = authRepository.login(email, password)) {
                is Resource.Success -> {
                    val response = result.data!!

                    // Save token and user
                    response.token?.let { prefsManager.saveAuthToken(it) }
                    response.user?.let { prefsManager.saveUser(it) }

                    Toast.makeText(this@LoginActivity, "Login successful!", Toast.LENGTH_SHORT).show()
                    navigateToMain()
                }

                is Resource.Error -> {
                    showLoading(false)
                    Toast.makeText(this@LoginActivity, result.message, Toast.LENGTH_LONG).show()
                }

                is Resource.Loading -> {
                    // Already showing loading
                }
            }
        }
    }

    /**
     * Shows the loading indicator.
     *
     * @param isLoading Whether to show the loading indicator.
     */
    private fun showLoading(isLoading: Boolean) {
        binding.progressBar.visibility = if (isLoading) View.VISIBLE else View.GONE
        binding.btnLogin.isEnabled = !isLoading
        binding.etEmail.isEnabled = !isLoading
        binding.etPassword.isEnabled = !isLoading
    }

    /**
     * Navigates to the main activity.
     */
    private fun navigateToMain() {
        startActivity(Intent(this, MainActivity::class.java))
        finish()
    }
}
