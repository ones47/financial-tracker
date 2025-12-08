/**
 * @file config.js
 * @description This file contains the configuration and helper functions for the application.
 * @author Jules
 */

/**
 * The API URL.
 * @type {string}
 */
const API_URL = 'http://localhost:5000/api';

/**
 * Gets the auth token from local storage.
 * @returns {string|null} The auth token or null if not found.
 */
function getAuthToken() {
    return localStorage.getItem('authToken');
}

/**
 * Gets the current user from local storage.
 * @returns {object|null} The current user or null if not found.
 */
function getCurrentUser() {
    const userStr = localStorage.getItem('user');
    return userStr ? JSON.parse(userStr) : null;
}

/**
 * Makes an authenticated API call.
 * @param {string} endpoint - The API endpoint.
 * @param {object} options - The options for the API call.
 * @returns {Promise<object>} The response from the API.
 */
async function apiCall(endpoint, options = {}) {
    const token = getAuthToken();
    
    const defaultOptions = {
        headers: {
            'Content-Type': 'application/json',
            ...(token && { 'Authorization': `Bearer ${token}` })
        }
    };
    
    const finalOptions = {
        ...defaultOptions,
        ...options,
        headers: {
            ...defaultOptions.headers,
            ...options.headers
        }
    };
    
    try {
        const response = await fetch(`${API_URL}${endpoint}`, finalOptions);
        const data = await response.json();
        return { success: response.ok, data, status: response.status };
    } catch (error) {
        console.error('API call error:', error);
        return { success: false, error: error.message };
    }
}

/**
 * Checks if the user is authenticated.
 * @returns {boolean} Whether the user is authenticated.
 */
function isAuthenticated() {
    return !!getAuthToken() && !!getCurrentUser();
}

/**
 * Redirects to the auth page if not authenticated.
 * @returns {boolean} Whether the user is authenticated.
 */
function requireAuth() {
    if (!isAuthenticated()) {
        window.location.href = 'auth.html';
        return false;
    }
    return true;
}

/**
 * Formats a currency amount.
 * @param {number} amount - The amount to format.
 * @returns {string} The formatted currency amount.
 */
function formatCurrency(amount) {
    return `KES ${parseFloat(amount).toLocaleString('en-KE', { 
        minimumFractionDigits: 2, 
        maximumFractionDigits: 2 
    })}`;
}

/**
 * Formats a date string.
 * @param {string} dateStr - The date string to format.
 * @returns {string} The formatted date string.
 */
function formatDate(dateStr) {
    return new Date(dateStr).toLocaleDateString('en-KE', {
        year: 'numeric',
        month: 'short',
        day: 'numeric'
    });
}

/**
 * Gets today's date in YYYY-MM-DD format.
 * @returns {string} Today's date in YYYY-MM-DD format.
 */
function getTodayDate() {
    return new Date().toISOString().split('T')[0];
}

/**
 * Shows a toast notification.
 * @param {string} message - The message to show.
 * @param {string} type - The type of toast.
 * @returns {void}
 */
function showToast(message, type = 'success') {
    const toastHtml = `
        <div class="toast-container position-fixed bottom-0 end-0 p-3" style="z-index: 11">
            <div class="toast show" role="alert">
                <div class="toast-header bg-${type} text-white">
                    <strong class="me-auto">
                        <i class="bi bi-${type === 'success' ? 'check-circle' : 'exclamation-triangle'}"></i>
                        ${type === 'success' ? 'Success' : 'Error'}
                    </strong>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="toast"></button>
                </div>
                <div class="toast-body">${message}</div>
            </div>
        </div>
    `;
    
    const tempDiv = document.createElement('div');
    tempDiv.innerHTML = toastHtml;
    document.body.appendChild(tempDiv);
    
    setTimeout(() => tempDiv.remove(), 4000);
}

/**
 * Shows an alert.
 * @param {string} containerId - The ID of the container to show the alert in.
 * @param {string} type - The type of alert.
 * @param {string} message - The message to show.
 * @returns {void}
 */
function showAlert(containerId, type, message) {
    const container = document.getElementById(containerId);
    if (!container) return;
    
    container.innerHTML = `
        <div class="alert alert-${type} alert-dismissible fade show" role="alert">
            <i class="bi bi-${type === 'success' ? 'check-circle' : 'exclamation-triangle'}-fill me-2"></i>
            ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </div>
    `;
    
    setTimeout(() => {
        const alert = container.querySelector('.alert');
        if (alert) {
            const bsAlert = new bootstrap.Alert(alert);
            bsAlert.close();
        }
    }, 5000);
}
