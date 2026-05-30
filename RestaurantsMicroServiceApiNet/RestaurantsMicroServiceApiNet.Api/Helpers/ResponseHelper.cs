namespace RestaurantsMicroServiceApiNet.Helpers
{
    public class ResponseHelper
    {
        /// <summary>
        /// Creates a successful response with data
        /// </summary>
        /// <typeparam name="T">The type of data</typeparam>
        /// <param name="data">The data to return</param>
        /// <param name="message">Optional success message</param>
        /// <param name="statusCode">HTTP status code (default: 200)</param>
        /// <returns>Success API response</returns>
        public ApiResponse<T> CreateOkResponseService<T>(T data, string message = "Operation successful", int statusCode = 200)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = statusCode
            };
        }

        /// <summary>
        /// Creates a response for created resources
        /// </summary>
        /// <typeparam name="T">The type of data</typeparam>
        /// <param name="data">The created data</param>
        /// <param name="message">Optional creation message</param>
        /// <returns>Created API response</returns>
        public ApiResponse<T> CreateCreatedResponseService<T>(T data, string message = "Resource created successfully")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = 201
            };
        }

        /// <summary>
        /// Creates a response for no content operations
        /// </summary>
        /// <typeparam name="T">The type of data (usually object)</typeparam>
        /// <param name="message">Optional message</param>
        /// <returns>No content API response</returns>
        public ApiResponse<T> CreateNoContentResponseService<T>(string message = "Operation completed successfully")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                StatusCode = 204
            };
        }

        /// <summary>
        /// Creates a not found response
        /// </summary>
        /// <typeparam name="T">The type of data (usually object)</typeparam>
        /// <param name="message">Not found message</param>
        /// <returns>Not found API response</returns>
        public ApiResponse<T> CreateNotFoundResponseService<T>(string message = "Resource not found")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = 404
            };
        }

        /// <summary>
        /// Creates a bad request response with validation errors
        /// </summary>
        /// <typeparam name="T">The type of data (usually object)</typeparam>
        /// <param name="errors">List of validation errors</param>
        /// <param name="message">Optional error message</param>
        /// <returns>Bad request API response</returns>
        public ApiResponse<T> CreateBadRequestResponseService<T>(List<string> errors, string message = "Validation failed")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Errors = errors ?? new List<string>(),
                StatusCode = 400
            };
        }

        /// <summary>
        /// Creates a bad request response with a single error
        /// </summary>
        /// <typeparam name="T">The type of data (usually object)</typeparam>
        /// <param name="error">Single error message</param>
        /// <param name="message">Optional error message</param>
        /// <returns>Bad request API response</returns>
        public ApiResponse<T> CreateBadRequestResponseService<T>(string error, string message = "Request failed")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Errors = new List<string> { error },
                StatusCode = 400
            };
        }

        /// <summary>
        /// Creates an unauthorized response
        /// </summary>
        /// <typeparam name="T">The type of data (usually object)</typeparam>
        /// <param name="message">Unauthorized message</param>
        /// <returns>Unauthorized API response</returns>
        public ApiResponse<T> CreateUnauthorizedResponseService<T>(string message = "Unauthorized access")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = 401
            };
        }

        /// <summary>
        /// Creates a forbidden response
        /// </summary>
        /// <typeparam name="T">The type of data (usually object)</typeparam>
        /// <param name="message">Forbidden message</param>
        /// <returns>Forbidden API response</returns>
        public ApiResponse<T> CreateForbiddenResponseService<T>(string message = "Access forbidden")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = 403
            };
        }

        /// <summary>
        /// Creates a conflict response
        /// </summary>
        /// <typeparam name="T">The type of data (usually object)</typeparam>
        /// <param name="message">Conflict message</param>
        /// <returns>Conflict API response</returns>
        public ApiResponse<T> CreateConflictResponseService<T>(string message = "Resource conflict")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = 409
            };
        }

        /// <summary>
        /// Creates an internal server error response
        /// </summary>
        /// <typeparam name="T">The type of data (usually object)</typeparam>
        /// <param name="message">Error message</param>
        /// <param name="errors">Optional list of error details</param>
        /// <returns>Internal server error API response</returns>
        public ApiResponse<T> CreateInternalServerErrorResponseService<T>(string message = "An internal server error occurred", List<string>? errors = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Errors = errors ?? new List<string>(),
                StatusCode = 500
            };
        }

        /// <summary>
        /// Creates a custom error response
        /// </summary>
        /// <typeparam name="T">The type of data (usually object)</typeparam>
        /// <param name="statusCode">HTTP status code</param>
        /// <param name="message">Error message</param>
        /// <param name="errors">Optional list of error details</param>
        /// <returns>Custom error API response</returns>
        public ApiResponse<T> CreateErrorResponseService<T>(int statusCode, string message, List<string>? errors = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Errors = errors ?? new List<string>(),
                StatusCode = statusCode
            };
        }
    }
}
