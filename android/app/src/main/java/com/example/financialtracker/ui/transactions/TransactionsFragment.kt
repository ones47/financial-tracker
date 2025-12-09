package com.example.financialtracker.ui.transactions

import android.os.Bundle
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.ArrayAdapter
import android.widget.EditText
import android.widget.RadioButton
import android.widget.RadioGroup
import android.widget.Spinner
import android.widget.Toast
import androidx.appcompat.app.AlertDialog
import androidx.fragment.app.Fragment
import androidx.lifecycle.ViewModelProvider
import androidx.recyclerview.widget.LinearLayoutManager
import com.example.financialtracker.R
import com.example.financialtracker.data.model.Account
import com.example.financialtracker.data.model.Transaction
import com.example.financialtracker.data.model.TransactionType
import com.example.financialtracker.databinding.FragmentTransactionsBinding

class TransactionsFragment : Fragment() {

    private var _binding: FragmentTransactionsBinding? = null
    private val binding get() = _binding!!

    private lateinit var viewModel: TransactionViewModel
    private lateinit var transactionAdapter: TransactionAdapter
    private val accounts = mutableListOf<Account>()

    override fun onCreateView(
        inflater: LayoutInflater,
        container: ViewGroup?,
        savedInstanceState: Bundle?
    ): View {
        viewModel = ViewModelProvider(this).get(TransactionViewModel::class.java)
        _binding = FragmentTransactionsBinding.inflate(inflater, container, false)
        return binding.root
    }

    override fun onViewCreated(view: View, savedInstanceState: Bundle?) {
        super.onViewCreated(view, savedInstanceState)

        setupRecyclerView()

        viewModel.allTransactions.observe(viewLifecycleOwner) { transactions ->
            transactionAdapter.submitList(transactions)
        }

        viewModel.allAccounts.observe(viewLifecycleOwner) { newAccounts ->
            accounts.clear()
            accounts.addAll(newAccounts)
            transactionAdapter.setAccounts(newAccounts)
        }

        binding.fabAddTransaction.setOnClickListener {
            showAddTransactionDialog()
        }
    }

    private fun setupRecyclerView() {
        transactionAdapter = TransactionAdapter()
        binding.recyclerViewTransactions.layoutManager = LinearLayoutManager(requireContext())
        binding.recyclerViewTransactions.adapter = transactionAdapter
    }

    private fun showAddTransactionDialog() {
        if (accounts.isEmpty()) {
            Toast.makeText(requireContext(), "Please add an account first", Toast.LENGTH_SHORT).show()
            return
        }

        val dialogView = LayoutInflater.from(requireContext()).inflate(R.layout.dialog_add_transaction, null)
        val spinnerAccount = dialogView.findViewById<Spinner>(R.id.spinner_account)
        val editTextAmount = dialogView.findViewById<EditText>(R.id.edit_text_amount)
        val radioGroupType = dialogView.findViewById<RadioGroup>(R.id.radio_group_type)
        val editTextDescription = dialogView.findViewById<EditText>(R.id.edit_text_description)

        val accountAdapter = ArrayAdapter(requireContext(), android.R.layout.simple_spinner_item, accounts.map { it.accountName })
        accountAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item)
        spinnerAccount.adapter = accountAdapter

        AlertDialog.Builder(requireContext())
            .setTitle("Add Transaction")
            .setView(dialogView)
            .setPositiveButton("Add") { _, _ ->
                val selectedAccount = accounts[spinnerAccount.selectedItemPosition]
                val amount = editTextAmount.text.toString().toDoubleOrNull() ?: 0.0
                val selectedRadioButtonId = radioGroupType.checkedRadioButtonId
                val transactionType = if (selectedRadioButtonId == R.id.radio_credit) {
                    TransactionType.CREDIT
                } else {
                    TransactionType.DEBIT
                }
                val description = editTextDescription.text.toString()

                if (amount > 0 && description.isNotBlank()) {
                    val newTransaction = Transaction(
                        accountId = selectedAccount.id,
                        type = transactionType,
                        amount = amount,
                        description = description
                    )
                    viewModel.addTransaction(newTransaction)
                } else {
                    Toast.makeText(requireContext(), "Please fill in all fields", Toast.LENGTH_SHORT).show()
                }
            }
            .setNegativeButton("Cancel", null)
            .show()
    }

    override fun onDestroyView() {
        super.onDestroyView()
        _binding = null
    }
}
