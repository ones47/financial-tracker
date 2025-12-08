# Financial Tracker

Financial Tracker is a full-stack application designed to help users manage their personal finances. It consists of a .NET backend, a web-based frontend, and an Android application.

## Table of Contents

- [Features](#features)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
  - [Prerequisites](#prerequisites)
  - [Backend Setup](#backend-setup)
  - [Frontend Setup](#frontend-setup)
  - [Android Setup](#android-setup)
- [Usage](#usage)
- [API Endpoints](#api-endpoints)

## Features

- User authentication (registration and login)
- Account management (create, view, update, delete)
- Transaction tracking (income, expenses, transfers)
- Dashboard overview of financial health
- System and user-defined transaction labels

## Project Structure

The repository is organized into three main components:

- **AuthServer/**: The backend of the application, built with C# and .NET. It provides a RESTful API for user authentication, account management, and transaction tracking.
- **frontend/**: The web-based frontend of the application, built with HTML, CSS, and JavaScript. It provides a user-friendly interface for interacting with the backend.
- **android/**: The Android application, built with Kotlin. It provides a mobile experience for managing finances on the go.

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download)
- [Node.js and npm](https://nodejs.org/en/download/)
- [Android Studio](https://developer.android.com/studio)
- [PostgreSQL](https://www.postgresql.org/download/)

### Backend Setup

1.  **Navigate to the `AuthServer` directory:**
    ```bash
    cd AuthServer
    ```

2.  **Restore the dependencies:**
    ```bash
    dotnet restore
    ```

3.  **Update the database connection string:**
    Open `appsettings.json` and update the `DefaultConnection` string with your PostgreSQL credentials.

4.  **Apply the database migrations:**
    ```bash
    dotnet ef database update
    ```

5.  **Run the application:**
    ```bash
    dotnet run
    ```
    The backend will be available at `http://localhost:5000`.

### Frontend Setup

1.  **Navigate to the `frontend` directory:**
    ```bash
    cd frontend
    ```

2.  **Install the dependencies:**
    ```bash
    npm install
    ```

3.  **Open `index.html` in your browser.**

### Android Setup

1.  **Open the `android` directory in Android Studio.**

2.  **Update the API base URL:**
    Open `app/src/main/java/com/example/financialtracker/utils/Constants.kt` and update the `BASE_URL` constant with the IP address of your backend server.

3.  **Build and run the application.**

## Usage

1.  **Register a new user** using the web frontend or the Android application.
2.  **Log in** with your credentials.
3.  **Create accounts** to track your finances.
4.  **Add transactions** to your accounts to track your income and expenses.
5.  **View your dashboard** to get an overview of your financial health.

## API Endpoints

The backend provides the following API endpoints:

- `POST /api/auth/register`: Register a new user.
- `POST /api/auth/login`: Log in a user.
- `GET /api/account`: Get all accounts for the user.
- `POST /api/account`: Create a new account.
- `GET /api/account/{id}`: Get an account by its ID.
- `DELETE /api/account/{id}`: Delete an account.
- `GET /api/transaction`: Get all transactions for the user.
- `POST /api/transaction`: Create a new transaction.
- `POST /api/transaction/transfer`: Create a new transfer.
- `DELETE /api/transaction/{id}`: Delete a transaction.
- `GET /api/transaction/dashboard`: Get the dashboard.
- `GET /api/label`: Get all labels for the user.
