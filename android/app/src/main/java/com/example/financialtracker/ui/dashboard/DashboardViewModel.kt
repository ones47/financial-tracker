package com.example.financialtracker.ui.dashboard

import android.app.Application
import androidx.lifecycle.AndroidViewModel
import androidx.lifecycle.LiveData
import androidx.lifecycle.viewModelScope
import com.example.financialtracker.data.db.AppDatabase
import com.example.financialtracker.data.model.Account
import com.example.financialtracker.data.repository.AccountRepository
import kotlinx.coroutines.launch

class DashboardViewModel(application: Application) : AndroidViewModel(application) {

    private val accountRepository: AccountRepository
    val allAccounts: LiveData<List<Account>>

    init {
        val accountDao = AppDatabase.getDatabase(application).accountDao()
        accountRepository = AccountRepository(accountDao)
        allAccounts = accountRepository.getAllAccounts()
    }

    fun addAccount(account: Account) {
        viewModelScope.launch {
            accountRepository.insertAccount(account)
        }
    }
}
