package com.example.financialtracker.ui.transactions

import android.os.Bundle
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.ArrayAdapter
import androidx.fragment.app.DialogFragment
import androidx.lifecycle.ViewModelProvider
import com.example.financialtracker.R
import com.example.financialtracker.databinding.DialogAddTransactionBinding
import com.example.financialtracker.ui.accounts.AccountsViewModel

class AddTransactionDialog : DialogFragment() {

    private var _binding: DialogAddTransactionBinding? = null
    private val binding get() = _binding!!

    private lateinit var viewModel: TransactionsViewModel
    private lateinit var accountsViewModel: AccountsViewModel

    override fun onCreateView(
        inflater: LayoutInflater,
        container: ViewGroup?,
        savedInstanceState: Bundle?
    ): View {
        viewModel = ViewModelProvider(requireParentFragment()).get(TransactionsViewModel::class.java)
        accountsViewModel = ViewModelProvider(requireActivity()).get(AccountsViewModel::class.java)
        _binding = DialogAddTransactionBinding.inflate(inflater, container, false)
        return binding.root
    }

    override fun onViewCreated(view: View, savedInstanceState: Bundle?) {
        super.onViewCreated(view, savedInstanceState)

        accountsViewModel.accounts.observe(viewLifecycleOwner) { result ->
            if (result is com.example.financialtracker.utils.Resource.Success) {
                val adapter = ArrayAdapter(
                    requireContext(),
                    android.R.layout.simple_spinner_item,
                    result.data?.map { it.accountName } ?: emptyList()
                )
                binding.spinnerAccount.adapter = adapter
            }
        }

        binding.buttonAdd.setOnClickListener {
            val accountName = binding.spinnerAccount.selectedItem.toString()
            val accountId = accountsViewModel.accounts.value?.data?.find { it.accountName == accountName }?.id
            val transactionType = if (binding.radioButtonIncome.isChecked) "Credit" else "Debit"
            val amount = binding.editTextAmount.text.toString().toDoubleOrNull() ?: 0.0
            val description = binding.editTextDescription.text.toString()

            if (accountId != null) {
                viewModel.createTransaction(
                    accountId,
                    transactionType,
                    amount,
                    "", // TODO: Get date from user
                    description,
                    0, // TODO: Get label from user
                    null
                )
                dismiss()
            }
        }
    }

    override fun onDestroyView() {
        super.onDestroyView()
        _binding = null
    }
}
