package com.example.financialtracker.data.repository

import androidx.lifecycle.LiveData
import com.example.financialtracker.data.db.AccountDao
import com.example.financialtracker.data.model.Account

class AccountRepository(private val accountDao: AccountDao) {

    fun getAllAccounts(): LiveData<List<Account>> {
        return accountDao.getAllAccounts()
    }

    suspend fun insertAccount(account: Account) {
        accountDao.insertAccount(account)
    }
}
