package com.example.financialtracker.ui.dashboard

import android.os.Bundle
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.EditText
import android.widget.Toast
import androidx.appcompat.app.AlertDialog
import androidx.fragment.app.Fragment
import androidx.lifecycle.ViewModelProvider
import androidx.recyclerview.widget.LinearLayoutManager
import com.example.financialtracker.R
import com.example.financialtracker.data.model.Account
import com.example.financialtracker.databinding.FragmentDashboardBinding
import com.example.financialtracker.ui.accounts.AccountAdapter

class DashboardFragment : Fragment() {

    private var _binding: FragmentDashboardBinding? = null
    private val binding get() = _binding!!

    private lateinit var viewModel: DashboardViewModel
    private lateinit var accountAdapter: AccountAdapter

    override fun onCreateView(
        inflater: LayoutInflater,
        container: ViewGroup?,
        savedInstanceState: Bundle?
    ): View {
        viewModel = ViewModelProvider(this).get(DashboardViewModel::class.java)
        _binding = FragmentDashboardBinding.inflate(inflater, container, false)
        return binding.root
    }

    override fun onViewCreated(view: View, savedInstanceState: Bundle?) {
        super.onViewCreated(view, savedInstanceState)

        setupRecyclerView()

        viewModel.allAccounts.observe(viewLifecycleOwner) { accounts ->
            accountAdapter.submitList(accounts)
        }

        binding.fabAddAccount.setOnClickListener {
            showAddAccountDialog()
        }
    }

    private fun setupRecyclerView() {
        accountAdapter = AccountAdapter()
        binding.recyclerViewAccounts.layoutManager = LinearLayoutManager(requireContext())
        binding.recyclerViewAccounts.adapter = accountAdapter
    }

    private fun showAddAccountDialog() {
        val dialogView = LayoutInflater.from(requireContext()).inflate(R.layout.dialog_add_account, null)
        val editTextAccountName = dialogView.findViewById<EditText>(R.id.edit_text_account_name)
        val editTextAccountType = dialogView.findViewById<EditText>(R.id.edit_text_account_type)
        val editTextStartingBalance = dialogView.findViewById<EditText>(R.id.edit_text_starting_balance)

        AlertDialog.Builder(requireContext())
            .setTitle("Add Account")
            .setView(dialogView)
            .setPositiveButton("Add") { _, _ ->
                val accountName = editTextAccountName.text.toString()
                val accountType = editTextAccountType.text.toString()
                val startingBalance = editTextStartingBalance.text.toString().toDoubleOrNull() ?: 0.0

                if (accountName.isNotBlank() && accountType.isNotBlank()) {
                    val newAccount = Account(
                        accountName = accountName,
                        accountType = accountType,
                        balance = startingBalance
                    )
                    viewModel.addAccount(newAccount)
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
