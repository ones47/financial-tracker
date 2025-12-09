package com.example.financialtracker.data.repository

import androidx.lifecycle.LiveData
import com.example.financialtracker.data.db.AppDatabase
import com.example.financialtracker.data.model.Transaction
import com.example.financialtracker.data.model.TransactionType

class TransactionRepository(private val db: AppDatabase) {

    fun getAllTransactions(): LiveData<List<Transaction>> {
        return db.transactionDao().getAllTransactions()
    }

    suspend fun insertTransaction(transaction: Transaction) {
        db.withTransaction {
            val account = db.accountDao().getAccountById(transaction.accountId)
            if (account != null) {
                db.transactionDao().insertTransaction(transaction)
                val newBalance = if (transaction.type == TransactionType.CREDIT) {
                    account.balance + transaction.amount
                } else {
                    account.balance - transaction.amount
                }
                db.accountDao().updateAccount(account.copy(balance = newBalance))
            }
        }
    }
}
