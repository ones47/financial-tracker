package com.example.financialtracker.ui.transactions

import androidx.lifecycle.LiveData
import androidx.lifecycle.MutableLiveData
import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.example.financialtracker.data.model.Transaction
import com.example.financialtracker.data.repository.TransactionRepository
import com.example.financialtracker.utils.Resource
import kotlinx.coroutines.launch

/**
 * The transactions view model.
 */
class TransactionsViewModel : ViewModel() {

    private val transactionRepository = TransactionRepository()

    private val _transactions = MutableLiveData<Resource<List<Transaction>>>()
    val transactions: LiveData<Resource<List<Transaction>>> = _transactions

    /**
     * Fetches the transactions.
     */
    fun fetchTransactions() {
        viewModelScope.launch {
            _transactions.value = Resource.Loading()
            val result = transactionRepository.getTransactions()
            if (result is Resource.Success) {
                _transactions.value = Resource.Success(result.data?.transactions ?: emptyList())
            } else {
                _transactions.value = Resource.Error(result.message ?: "Unknown error")
            }
        }
    }

    /**
     * Creates a new transaction.
     *
     * @param accountId The account ID.
     * @param transactionType The transaction type.
     * @param amount The amount.
     * @param transactionDate The transaction date.
     * @param description The description.
     * @param labelId The label ID.
     * @param feeAmount The fee amount.
     */
    fun createTransaction(
        accountId: Int,
        transactionType: String,
        amount: Double,
        transactionDate: String,
        description: String,
        labelId: Int,
        feeAmount: Double?
    ) {
        viewModelScope.launch {
            transactionRepository.createTransaction(
                accountId,
                transactionType,
                amount,
                transactionDate,
                description,
                labelId,
                feeAmount
            )
            fetchTransactions()
        }
    }
}
