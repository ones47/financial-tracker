/**
 * @file app.js
 * @description This file contains the main JavaScript code for the application.
 * @author Jules
 */

/**
 * The global state of the application.
 * @property {Array} accounts - The accounts.
 * @property {Array} labels - The labels.
 * @property {Array} transactions - The transactions.
 * @property {string} currentPage - The current page.
 * @global
 */
let accounts = [];
let labels = [];
let transactions = [];
let currentPage = 'overview';

/**
 * Initializes the dashboard.
 * @returns {void}
 */
document.addEventListener('DOMContentLoaded', async () => {
    // Check authentication
    if (!requireAuth()) return;
    
    // Display username
    const user = getCurrentUser();
    document.getElementById('username').textContent = user.username;
    
    // Load initial data
    await loadInitialData();
    
    // Load default page
    loadPage('overview');
});

/**
 * Loads the initial data.
 * @returns {void}
 */
async function loadInitialData() {
    try {
        await Promise.all([
            loadAccounts(),
            loadLabels()
        ]);
    } catch (error) {
        console.error('Error loading initial data:', error);
        showToast('Failed to load data', 'danger');
    }
}

/**
 * Loads the accounts.
 * @returns {void}
 */
async function loadAccounts() {
    const result = await apiCall('/account');
    if (result.success && result.data.success) {
        accounts = result.data.accounts || [];
    }
}

/**
 * Loads the labels.
 * @returns {void}
 */
async function loadLabels() {
    const result = await apiCall('/label');
    if (result.success && result.data.success) {
        labels = result.data.labels || [];
    }
}

/**
 * Logs the user out.
 * @returns {void}
 */
function logout() {
    localStorage.removeItem('authToken');
    localStorage.removeItem('user');
    window.location.href = 'auth.html';
}

/**
 * Loads a page dynamically.
 * @param {string} pageName - The name of the page to load.
 * @returns {void}
 */
async function loadPage(pageName) {
    currentPage = pageName;
    
    // Update sidebar active state
    document.querySelectorAll('#sidebar .nav-link').forEach(link => {
        link.classList.remove('active');
    });
    
    // Find and activate the clicked link safely
    const clickedLink = document.querySelector(`#sidebar .nav-link[onclick*="${pageName}"]`);
    if (clickedLink) {
        clickedLink.classList.add('active');
    }
    
    const content = document.getElementById('mainContent');
    content.innerHTML = '<div class="text-center py-5"><div class="spinner-border text-primary"></div></div>';
    
    try {
        switch(pageName) {
            case 'overview':
                await loadOverviewPage();
                break;
            case 'accounts':
                await loadAccountsPage();
                break;
            case 'transactions':
                await loadTransactionsPage();
                break;
            case 'reports':
                await loadReportsPage();
                break;
            case 'labels':
                await loadLabelsPage();
                break;
            default:
                content.innerHTML = '<div class="alert alert-warning">Page not found</div>';
        }
    } catch (error) {
        console.error('Error loading page:', error);
        content.innerHTML = '<div class="alert alert-danger">Failed to load page</div>';
    }
}

/**
 * Loads the overview page.
 * @returns {void}
 */
async function loadOverviewPage() {
    const result = await apiCall('/transaction/dashboard');
    
    if (!result.success || !result.data.success) {
        document.getElementById('mainContent').innerHTML = '<div class="alert alert-danger">Failed to load dashboard</div>';
        return;
    }
    
    const dashboard = result.data;
    
    document.getElementById('mainContent').innerHTML = `
        <h2 class="mb-4"><i class="bi bi-speedometer2"></i> Dashboard Overview</h2>
        
        <!-- Stats Cards -->
        <div class="row g-4 mb-4">
            <div class="col-md-3">
                <div class="card stat-card">
                    <div class="card-body">
                        <h6 class="text-muted mb-2">Total Balance</h6>
                        <h3 class="mb-0">${formatCurrency(dashboard.totalBalance)}</h3>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card stat-card income-card">
                    <div class="card-body">
                        <h6 class="text-muted mb-2">Income (30 days)</h6>
                        <h3 class="mb-0 text-success">${formatCurrency(dashboard.totalIncome)}</h3>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card stat-card expense-card">
                    <div class="card-body">
                        <h6 class="text-muted mb-2">Expenses (30 days)</h6>
                        <h3 class="mb-0 text-danger">${formatCurrency(dashboard.totalExpenses)}</h3>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card stat-card">
                    <div class="card-body">
                        <h6 class="text-muted mb-2">Net Position</h6>
                        <h3 class="mb-0 ${dashboard.netPosition >= 0 ? 'text-success' : 'text-danger'}">
                            ${formatCurrency(dashboard.netPosition)}
                        </h3>
                    </div>
                </div>
            </div>
        </div>
        
        <div class="row g-4">
            <!-- Accounts Summary -->
            <div class="col-md-6">
                <div class="card">
                    <div class="card-header bg-white">
                        <h5 class="mb-0"><i class="bi bi-wallet2"></i> Your Accounts</h5>
                    </div>
                    <div class="card-body">
                        ${renderAccountsSummary(dashboard.accounts || [])}
                    </div>
                </div>
            </div>
            
            <!-- Recent Transactions -->
            <div class="col-md-6">
                <div class="card">
                    <div class="card-header bg-white">
                        <h5 class="mb-0"><i class="bi bi-clock-history"></i> Recent Transactions</h5>
                    </div>
                    <div class="card-body">
                        ${renderRecentTransactions(dashboard.recentTransactions || [])}
                    </div>
                </div>
            </div>
        </div>
    `;
}

/**
 * Renders the accounts summary.
 * @param {Array} accountsList - The list of accounts.
 * @returns {string} The HTML for the accounts summary.
 */
function renderAccountsSummary(accountsList) {
    if (!accountsList || accountsList.length === 0) {
        return '<p class="text-muted">No accounts yet. <a href="#" onclick="loadPage(\'accounts\')">Add your first account</a></p>';
    }
    
    return accountsList.map(acc => `
        <div class="d-flex justify-content-between align-items-center mb-3 pb-3 border-bottom">
            <div>
                <h6 class="mb-0">${acc.accountName}</h6>
                <small class="text-muted">${acc.accountType}</small>
            </div>
            <div class="text-end">
                <h5 class="mb-0">${formatCurrency(acc.currentBalance)}</h5>
                <span class="badge ${acc.isActive ? 'bg-success' : 'bg-secondary'} badge-sm">
                    ${acc.isActive ? 'Active' : 'Inactive'}
                </span>
            </div>
        </div>
    `).join('');
}

/**
 * Renders the recent transactions.
 * @param {Array} txns - The list of transactions.
 * @returns {string} The HTML for the recent transactions.
 */
function renderRecentTransactions(txns) {
    if (!txns || txns.length === 0) {
        return '<p class="text-muted">No transactions yet. <a href="#" onclick="loadPage(\'transactions\')">Add your first transaction</a></p>';
    }
    
    return txns.slice(0, 5).map(txn => `
        <div class="d-flex justify-content-between align-items-center mb-3 pb-3 border-bottom">
            <div>
                <h6 class="mb-0">${txn.description || txn.labelName}</h6>
                <small class="text-muted">${txn.accountName} • ${formatDate(txn.transactionDate)}</small>
            </div>
            <div class="text-end">
                <span class="badge ${txn.transactionType === 'Credit' ? 'bg-success' : 'bg-danger'}">
                    ${txn.transactionType === 'Credit' ? '+' : '-'}${formatCurrency(txn.amount)}
                </span>
            </div>
        </div>
    `).join('');
}

/**
 * Loads the accounts page.
 * @returns {void}
 */
async function loadAccountsPage() {
    await loadAccounts();
    
    document.getElementById('mainContent').innerHTML = `
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h2><i class="bi bi-wallet2"></i> Accounts</h2>
            <button class="btn btn-primary" onclick="showAccountModal()">
                <i class="bi bi-plus-circle"></i> Add Account
            </button>
        </div>
        
        <div id="accountsGrid" class="row g-4">
            ${renderAccountsGrid()}
        </div>
    `;
    
    loadAccountModal();
}

/**
 * Renders the accounts grid.
 * @returns {string} The HTML for the accounts grid.
 */
function renderAccountsGrid() {
    if (accounts.length === 0) {
        return `
            <div class="col-12 text-center py-5">
                <i class="bi bi-wallet2 display-1 text-muted"></i>
                <h4 class="mt-3">No accounts yet</h4>
                <p class="text-muted">Add your first account to start tracking your finances</p>
                <button class="btn btn-primary" onclick="showAccountModal()">
                    <i class="bi bi-plus-circle"></i> Add Account
                </button>
            </div>
        `;
    }
    
    return accounts.map(acc => `
        <div class="col-md-4">
            <div class="card account-card h-100">
                <div class="card-body">
                    <div class="d-flex justify-content-between align-items-start mb-3">
                        <div>
                            <h5 class="card-title mb-1">${acc.accountName}</h5>
                            <small class="text-muted">${acc.accountType}</small>
                        </div>
                        <span class="badge ${acc.isActive ? 'bg-success' : 'bg-secondary'}">
                            ${acc.isActive ? 'Active' : 'Inactive'}
                        </span>
                    </div>
                    <h3 class="mb-3">${formatCurrency(acc.currentBalance)}</h3>
                    <div class="d-flex justify-content-between align-items-center">
                        <small class="text-muted">Initial: ${formatCurrency(acc.initialBalance)}</small>
                    </div>
                </div>
            </div>
        </div>
    `).join('');
}

/**
 * Loads the account modal.
 * @returns {void}
 */
function loadAccountModal() {
    document.getElementById('modalsContainer').innerHTML = `
        <div class="modal fade" id="accountModal" tabindex="-1">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">Add Account</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>
                    <form id="accountForm" onsubmit="handleAccountSubmit(event)">
                        <div class="modal-body">
                            <div class="mb-3">
                                <label class="form-label">Account Name</label>
                                <input type="text" class="form-control" id="accountName" required>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Account Type</label>
                                <select class="form-select" id="accountType" required>
                                    <option value="Cash">Cash</option>
                                    <option value="Bank">Bank Account</option>
                                    <option value="MobileMoney">Mobile Money (M-Pesa, Airtel)</option>
                                    <option value="SACCO">SACCO</option>
                                    <option value="Other">Other</option>
                                </select>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Initial Balance (KES)</label>
                                <input type="number" step="0.01" class="form-control" id="initialBalance" value="0" required>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                            <button type="submit" class="btn btn-primary">Save Account</button>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    `;
}

/**
 * Shows the account modal.
 * @returns {void}
 */
function showAccountModal() {
    const modal = new bootstrap.Modal(document.getElementById('accountModal'));
    modal.show();
}

/**
 * Handles the account form submission.
 * @param {Event} e - The event.
 * @returns {void}
 */
async function handleAccountSubmit(e) {
    e.preventDefault();
    
    const accountData = {
        accountName: document.getElementById('accountName').value,
        accountType: document.getElementById('accountType').value,
        initialBalance: parseFloat(document.getElementById('initialBalance').value)
    };
    
    const result = await apiCall('/account', {
        method: 'POST',
        body: JSON.stringify(accountData)
    });
    
    if (result.success && result.data.success) {
        bootstrap.Modal.getInstance(document.getElementById('accountModal')).hide();
        await loadAccountsPage();
        showToast('Account created successfully!', 'success');
    } else {
        showToast(result.data.message || 'Failed to create account', 'danger');
    }
}

/**
 * Loads the transactions page.
 * @returns {void}
 */
async function loadTransactionsPage() {
    document.getElementById('mainContent').innerHTML = `
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h2><i class="bi bi-list-ul"></i> Transactions</h2>
            <div class="btn-group">
                <button class="btn btn-success" onclick="showTransactionModal('Credit')">
                    <i class="bi bi-plus-circle"></i> Income
                </button>
                <button class="btn btn-danger" onclick="showTransactionModal('Debit')">
                    <i class="bi bi-dash-circle"></i> Expense
                </button>
                <button class="btn btn-primary" onclick="showTransferModal()">
                    <i class="bi bi-arrow-left-right"></i> Transfer
                </button>
            </div>
        </div>
        
        <div class="card">
            <div class="card-body">
                <div id="transactionsTable">Loading transactions...</div>
            </div>
        </div>
    `;
    
    await loadTransactionsList();
    loadTransactionModals();
}

/**
 * Loads the transactions list.
 * @returns {void}
 */
async function loadTransactionsList() {
    const result = await apiCall('/transaction');
    
    if (result.success && result.data.success) {
        transactions = result.data.transactions || [];
        renderTransactionsTable();
    }
}

/**
 * Renders the transactions table.
 * @returns {void}
 */
function renderTransactionsTable() {
    const container = document.getElementById('transactionsTable');
    
    if (transactions.length === 0) {
        container.innerHTML = `
            <div class="text-center py-5">
                <i class="bi bi-receipt display-1 text-muted"></i>
                <h4 class="mt-3">No transactions yet</h4>
                <p class="text-muted">Start recording your income and expenses</p>
            </div>
        `;
        return;
    }
    
    container.innerHTML = `
        <div class="table-responsive">
            <table class="table table-hover">
                <thead>
                    <tr>
                        <th>Date</th>
                        <th>Account</th>
                        <th>Description</th>
                        <th>Label</th>
                        <th class="text-end">Amount</th>
                        <th></th>
                    </tr>
                </thead>
                <tbody>
                    ${transactions.map(txn => `
                        <tr>
                            <td>${formatDate(txn.transactionDate)}</td>
                            <td>${txn.accountName}</td>
                            <td>${txn.description || '-'}</td>
                            <td>
                                <span class="badge" style="background-color: ${txn.labelColor}">
                                    ${txn.labelName}
                                </span>
                            </td>
                            <td class="text-end">
                                <span class="${txn.transactionType === 'Credit' ? 'text-success' : 'text-danger'}">
                                    ${txn.transactionType === 'Credit' ? '+' : '-'}${formatCurrency(txn.amount)}
                                </span>
                            </td>
                            <td>
                                <button class="btn btn-sm btn-danger" onclick="deleteTransaction(${txn.id})">
                                    <i class="bi bi-trash"></i>
                                </button>
                            </td>
                        </tr>
                    `).join('')}
                </tbody>
            </table>
        </div>
    `;
}

/**
 * Loads the transaction modals.
 * @returns {void}
 */
function loadTransactionModals() {
    document.getElementById('modalsContainer').innerHTML += `
        <!-- Transaction Modal -->
        <div class="modal fade" id="transactionModal" tabindex="-1">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title" id="transactionModalTitle">Add Transaction</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>
                    <form id="transactionForm" onsubmit="handleTransactionSubmit(event)">
                        <div class="modal-body">
                            <input type="hidden" id="transactionType">
                            <div class="mb-3">
                                <label class="form-label">Account</label>
                                <select class="form-select" id="transactionAccount" required></select>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Amount (KES)</label>
                                <input type="number" step="0.01" class="form-control" id="transactionAmount" required>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Label</label>
                                <select class="form-select" id="transactionLabel" required></select>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Date</label>
                                <input type="date" class="form-control" id="transactionDate" value="${getTodayDate()}" required>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Description</label>
                                <input type="text" class="form-control" id="transactionDescription">
                            </div>
                            <div class="form-check mb-3">
                                <input class="form-check-input" type="checkbox" id="hasFee" onchange="toggleFeeInput()">
                                <label class="form-check-label" for="hasFee">Transaction fee charged?</label>
                            </div>
                            <div class="mb-3" id="feeInputGroup" style="display:none;">
                                <label class="form-label">Fee Amount (KES)</label>
                                <input type="number" step="0.01" class="form-control" id="feeAmount">
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                            <button type="submit" class="btn btn-primary">Save Transaction</button>
                        </div>
                    </form>
                </div>
            </div>
        </div>

        <!-- Transfer Modal -->
        <div class="modal fade" id="transferModal" tabindex="-1">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">Transfer Money</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>
                    <form id="transferForm" onsubmit="handleTransferSubmit(event)">
                        <div class="modal-body">
                            <div class="mb-3">
                                <label class="form-label">From Account</label>
                                <select class="form-select" id="fromAccount" required></select>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">To Account</label>
                                <select class="form-select" id="toAccount" required></select>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Amount (KES)</label>
                                <input type="number" step="0.01" class="form-control" id="transferAmount" required>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Date</label>
                                <input type="date" class="form-control" id="transferDate" value="${getTodayDate()}" required>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Description</label>
                                <input type="text" class="form-control" id="transferDescription">
                            </div>
                            <div class="form-check mb-3">
                                <input class="form-check-input" type="checkbox" id="transferHasFee" onchange="toggleTransferFeeInput()">
                                <label class="form-check-label" for="transferHasFee">Transaction fee charged?</label>
                            </div>
                            <div id="transferFeeGroup" style="display:none;">
                                <div class="mb-3">
                                    <label class="form-label">Fee Amount (KES)</label>
                                    <input type="number" step="0.01" class="form-control" id="transferFeeAmount">
                                </div>
                                <div class="mb-3">
                                    <label class="form-label">Fee from Account</label>
                                    <select class="form-select" id="transferFeeAccount"></select>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                            <button type="submit" class="btn btn-primary">Transfer</button>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    `;
}

/**
 * Shows the transaction modal.
 * @param {string} type - The type of transaction.
 * @returns {void}
 */
function showTransactionModal(type) {
    document.getElementById('transactionType').value = type;
    document.getElementById('transactionModalTitle').textContent = 
        type === 'Credit' ? 'Add Income' : 'Add Expense';
    
    // Populate accounts
    const accountSelect = document.getElementById('transactionAccount');
    accountSelect.innerHTML = accounts
        .filter(a => a.isActive)
        .map(a => `<option value="${a.id}">${a.accountName}</option>`)
        .join('');
    
    // Populate labels based on type
    const labelSelect = document.getElementById('transactionLabel');
    const filteredLabels = labels.filter(l => {
        if (type === 'Credit') {
            return ['Salary', 'Freelance', 'Business Income', 'Gift Received', 'Refund'].includes(l.labelName);
        } else {
            return !['Salary', 'Freelance', 'Business Income', 'Gift Received', 'Refund', 'Transfer In', 'Transfer Out'].includes(l.labelName);
        }
    });
    
    labelSelect.innerHTML = filteredLabels
        .map(l => `<option value="${l.id}">${l.labelName}</option>`)
        .join('');
    
    new bootstrap.Modal(document.getElementById('transactionModal')).show();
}

/**
 * Handles the transaction form submission.
 * @param {Event} e - The event.
 * @returns {void}
 */
async function handleTransactionSubmit(e) {
    e.preventDefault();
    
    const hasFee = document.getElementById('hasFee').checked;
    const feeAmount = hasFee ? parseFloat(document.getElementById('feeAmount').value) : null;
    
    const transactionData = {
        accountId: parseInt(document.getElementById('transactionAccount').value),
        transactionType: document.getElementById('transactionType').value,
        amount: parseFloat(document.getElementById('transactionAmount').value),
        labelId: parseInt(document.getElementById('transactionLabel').value),
        transactionDate: document.getElementById('transactionDate').value,
        description: document.getElementById('transactionDescription').value,
        feeAmount: feeAmount
    };
    
    const result = await apiCall('/transaction', {
        method: 'POST',
        body: JSON.stringify(transactionData)
    });
    
    if (result.success && result.data.success) {
        bootstrap.Modal.getInstance(document.getElementById('transactionModal')).hide();
        await loadTransactionsList();
        showToast('Transaction created successfully!', 'success');
    } else {
        showToast(result.data.message || 'Failed to create transaction', 'danger');
    }
}

/**
 * Shows the transfer modal.
 * @returns {void}
 */
function showTransferModal() {
    const fromSelect = document.getElementById('fromAccount');
    const toSelect = document.getElementById('toAccount');
    const feeSelect = document.getElementById('transferFeeAccount');
    
    const activeAccounts = accounts.filter(a => a.isActive);
    const accountOptions = activeAccounts
        .map(a => `<option value="${a.id}">${a.accountName}</option>`)
        .join('');
    
    fromSelect.innerHTML = accountOptions;
    toSelect.innerHTML = accountOptions;
    feeSelect.innerHTML = accountOptions;
    
    new bootstrap.Modal(document.getElementById('transferModal')).show();
}

/**
 * Handles the transfer form submission.
 * @param {Event} e - The event.
 * @returns {void}
 */
async function handleTransferSubmit(e) {
    e.preventDefault();
    
    const hasFee = document.getElementById('transferHasFee').checked;
    const feeAmount = hasFee ? parseFloat(document.getElementById('transferFeeAmount').value) : null;
    const feeAccountId = hasFee ? parseInt(document.getElementById('transferFeeAccount').value) : null;
    
    const transferData = {
        fromAccountId: parseInt(document.getElementById('fromAccount').value),
        toAccountId: parseInt(document.getElementById('toAccount').value),
        amount: parseFloat(document.getElementById('transferAmount').value),
        transactionDate: document.getElementById('transferDate').value,
        description: document.getElementById('transferDescription').value,
        feeAmount: feeAmount,
        feeFromAccountId: feeAccountId
    };
    
    const result = await apiCall('/transaction/transfer', {
        method: 'POST',
        body: JSON.stringify(transferData)
    });
    
    if (result.success && result.data.success) {
        bootstrap.Modal.getInstance(document.getElementById('transferModal')).hide();
        await loadTransactionsList();
        showToast('Transfer completed successfully!', 'success');
    } else {
        showToast(result.data.message || 'Failed to create transfer', 'danger');
    }
}

/**
 * Deletes a transaction.
 * @param {number} id - The ID of the transaction to delete.
 * @returns {void}
 */
async function deleteTransaction(id) {
    if (!confirm('Are you sure you want to delete this transaction?')) return;
    
    const result = await apiCall(`/transaction/${id}`, { method: 'DELETE' });
    
    if (result.success && result.data.success) {
        await loadTransactionsList();
        showToast('Transaction deleted successfully!', 'success');
    } else {
        showToast(result.data.message || 'Failed to delete transaction', 'danger');
    }
}

/**
 * Toggles the fee input.
 * @returns {void}
 */
function toggleFeeInput() {
    const hasFee = document.getElementById('hasFee').checked;
    document.getElementById('feeInputGroup').style.display = hasFee ? 'block' : 'none';
}

/**
 * Toggles the transfer fee input.
 * @returns {void}
 */
function toggleTransferFeeInput() {
    const hasFee = document.getElementById('transferHasFee').checked;
    document.getElementById('transferFeeGroup').style.display = hasFee ? 'block' : 'none';
}

/**
 * Loads the reports page.
 * @returns {void}
 */
async function loadReportsPage() {
    document.getElementById('mainContent').innerHTML = `
        <h2 class="mb-4"><i class="bi bi-graph-up"></i> Reports</h2>
        <div class="alert alert-info">
            <i class="bi bi-info-circle"></i> Reports feature coming soon! 
            You'll be able to see detailed charts and analysis of your spending patterns.
        </div>
    `;
}

/**
 * Loads the labels page.
 * @returns {void}
 */
async function loadLabelsPage() {
    document.getElementById('mainContent').innerHTML = `
        <h2 class="mb-4"><i class="bi bi-tags"></i> Labels</h2>
        <div class="alert alert-info">
            <i class="bi bi-info-circle"></i> Custom labels management coming soon!
            You can already use system labels for your transactions.
        </div>
    `;
}
