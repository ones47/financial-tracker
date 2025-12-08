package com.example.financialtracker.ui.dashboard

import androidx.lifecycle.LiveData
import androidx.lifecycle.MutableLiveData
import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.example.financialtracker.data.model.DashboardResponse
import com.example.financialtracker.data.repository.TransactionRepository
import com.example.financialtracker.utils.Resource
import kotlinx.coroutines.launch

/**
 * The dashboard view model.
 */
class DashboardViewModel : ViewModel() {

    private val transactionRepository = TransactionRepository()

    private val _dashboardData = MutableLiveData<Resource<DashboardResponse>>()
    val dashboardData: LiveData<Resource<DashboardResponse>> = _dashboardData

    /**
     * Fetches the dashboard data.
     */
    fun fetchDashboardData() {
        viewModelScope.launch {
            _dashboardData.value = Resource.Loading()
            _dashboardData.value = transactionRepository.getDashboard()
        }
    }
}
