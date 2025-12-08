package com.example.financialtracker.ui.main

import android.os.Bundle
import androidx.appcompat.app.AppCompatActivity
import androidx.fragment.app.Fragment
import com.example.financialtracker.R
import com.example.financialtracker.databinding.ActivityMainBinding
import com.example.financialtracker.ui.accounts.AccountsFragment
import com.example.financialtracker.ui.dashboard.DashboardFragment
import com.example.financialtracker.ui.transactions.TransactionsFragment

class MainActivity : AppCompatActivity() {

    private lateinit var binding: ActivityMainBinding

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        binding = ActivityMainBinding.inflate(layoutInflater)
        setContentView(binding.root)

        binding.bottomNavigation.setOnNavigationItemSelectedListener { item ->
            var selectedFragment: Fragment? = null
            when (item.itemId) {
                R.id.navigation_dashboard -> selectedFragment = DashboardFragment()
                R.id.navigation_accounts -> selectedFragment = AccountsFragment()
                R.id.navigation_transactions -> selectedFragment = TransactionsFragment()
            }
            if (selectedFragment != null) {
                supportFragmentManager.beginTransaction()
                    .replace(R.id.fragment_container, selectedFragment).commit()
            }
            true
        }

        // Set default fragment
        if (savedInstanceState == null) {
            binding.bottomNavigation.selectedItemId = R.id.navigation_dashboard
        }
    }
}
