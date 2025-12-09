package com.example.financialtracker.data.model

import androidx.room.Entity
import androidx.room.PrimaryKey

@Entity(tableName = "accounts")
data class Account(
    @PrimaryKey(autoGenerate = true)
    val id: Int = 0,
    val accountName: String,
    val accountType: String,
    val balance: Double
)
