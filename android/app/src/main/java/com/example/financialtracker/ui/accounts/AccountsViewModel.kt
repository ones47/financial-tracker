package com.example.financialtracker.ui.accounts

import androidx.lifecycle.LiveData
import androidx.lifecycle.MutableLiveData
import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.example.financialtracker.data.model.Account
import com.example.financialtracker.data.repository.AccountRepository
import com.example.financialtracker.utils.Resource
import kotlinx.coroutines.launch

/**
 * The accounts view model.
 */
class AccountsViewModel : ViewModel() {

    private val accountRepository = AccountRepository()

    private val _accounts = MutableLiveData<Resource<List<Account>>>()
    val accounts: LiveData<Resource<List<Account>>> = _accounts

    /**
     * Fetches the accounts.
     */
    fun fetchAccounts() {
        viewModelScope.launch {
            _accounts.value = Resource.Loading()
            val result = accountRepository.getAccounts()
            if (result is Resource.Success) {
                _accounts.value = Resource.Success(result.data?.accounts ?: emptyList())
            } else {
                _accounts.value = Resource.Error(result.message ?: "Unknown error")
            }
        }
    }

    /**
     * Creates a new account.
     *
     * @param accountName The account name.
     * @param accountType The account type.
     * @param initialBalance The initial balance.
     */
    fun createAccount(accountName: String, accountType: String, initialBalance: Double) {
        viewModelScope.launch {
            accountRepository.createAccount(accountName, accountType, initialBalance)
            fetchAccounts()
        }
    }
}
