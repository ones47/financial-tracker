package com.example.financialtracker.ui.transactions

import android.app.Application
import androidx.lifecycle.AndroidViewModel
import androidx.lifecycle.LiveData
import androidx.lifecycle.viewModelScope
import com.example.financialtracker.data.db.AppDatabase
import com.example.financialtracker.data.model.Account
import com.example.financialtracker.data.model.Transaction
import com.example.financialtracker.data.repository.AccountRepository
import com.example.financialtracker.data.repository.TransactionRepository
import kotlinx.coroutines.launch

class TransactionViewModel(application: Application) : AndroidViewModel(application) {

    private val transactionRepository: TransactionRepository
    private val accountRepository: AccountRepository
    val allTransactions: LiveData<List<Transaction>>
    val allAccounts: LiveData<List<Account>>

    init {
        val db = AppDatabase.getDatabase(application)
        transactionRepository = TransactionRepository(db)
        accountRepository = AccountRepository(db.accountDao())
        allTransactions = transactionRepository.getAllTransactions()
        allAccounts = accountRepository.getAllAccounts()
    }

    fun addTransaction(transaction: Transaction) {
        viewModelScope.launch {
            transactionRepository.insertTransaction(transaction)
        }
    }
}
