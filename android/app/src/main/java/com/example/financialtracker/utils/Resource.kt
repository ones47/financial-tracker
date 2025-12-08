package com.example.financialtracker.utils

/**
 * A sealed class that represents a resource.
 *
 * @param T The type of the resource.
 * @property data The data of the resource.
 * @property message The message of the resource.
 */
sealed class Resource<T>(
    val data: T? = null,
    val message: String? = null
) {
    /**
     * A class that represents a successful resource.
     *
     * @param T The type of the resource.
     */
    class Success<T>(data: T) : Resource<T>(data)

    /**
     * A class that represents an error resource.
     *
     * @param T The type of the resource.
     */
    class Error<T>(message: String, data: T? = null) : Resource<T>(data, message)

    /**
     * A class that represents a loading resource.
     *
     * @param T The type of the resource.
     */
    class Loading<T> : Resource<T>()
}
