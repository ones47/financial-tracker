package com.example.financialtracker.ui.accounts

import android.os.Bundle
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.ArrayAdapter
import androidx.fragment.app.DialogFragment
import androidx.lifecycle.ViewModelProvider
import com.example.financialtracker.R
import com.example.financialtracker.databinding.DialogAddAccountBinding

class AddAccountDialog : DialogFragment() {

    private var _binding: DialogAddAccountBinding? = null
    private val binding get() = _binding!!

    private lateinit var viewModel: AccountsViewModel

    override fun onCreateView(
        inflater: LayoutInflater,
        container: ViewGroup?,
        savedInstanceState: Bundle?
    ): View {
        viewModel = ViewModelProvider(requireParentFragment()).get(AccountsViewModel::class.java)
        _binding = DialogAddAccountBinding.inflate(inflater, container, false)
        return binding.root
    }

    override fun onViewCreated(view: View, savedInstanceState: Bundle?) {
        super.onViewCreated(view, savedInstanceState)

        val accountTypes = resources.getStringArray(R.array.account_types)
        val adapter = ArrayAdapter(requireContext(), android.R.layout.simple_spinner_item, accountTypes)
        binding.spinnerAccountType.adapter = adapter

        binding.buttonAdd.setOnClickListener {
            val accountName = binding.editTextAccountName.text.toString()
            val accountType = binding.spinnerAccountType.selectedItem.toString()
            val initialBalance = binding.editTextInitialBalance.text.toString().toDoubleOrNull() ?: 0.0

            if (accountName.isNotEmpty()) {
                viewModel.createAccount(accountName, accountType, initialBalance)
                dismiss()
            }
        }
    }

    override fun onDestroyView() {
        super.onDestroyView()
        _binding = null
    }
}
