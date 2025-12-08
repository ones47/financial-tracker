package com.example.financialtracker.ui.main

import android.os.Bundle
import android.widget.TextView
import androidx.appcompat.app.AppCompatActivity
import com.example.financialtracker.R

/**
 * The main activity.
 */
class MainActivity : AppCompatActivity() {

    /**
     * Called when the activity is starting.
     *
     * @param savedInstanceState If the activity is being re-initialized after previously being shut down then this Bundle contains the data it most recently supplied in onSaveInstanceState(Bundle). Note: Otherwise it is null.
     */
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        // For now, just show a simple text view
        // We'll add proper UI in Phase 2
        val textView = TextView(this).apply {
            text = "Welcome to Financial Tracker!\n\nAuthentication successful!\n\nPhase 2 (Accounts & Transactions) coming next..."
            textSize = 18f
            setPadding(48, 48, 48, 48)
        }

        setContentView(textView)
    }
}
