namespace UsersManagementMicroServiceApiNet.Helpers
{
    public class ResponseHelper
    {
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

        public ApiResponse<T> CreateNoContentResponseService<T>(string message = "Operation completed successfully")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                StatusCode = 204
            };
        }

        public ApiResponse<T> CreateNotFoundResponseService<T>(string message = "Resource not found")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = 404
            };
        }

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

        public ApiResponse<T> CreateUnauthorizedResponseService<T>(string message = "Unauthorized access")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = 401
            };
        }

        public ApiResponse<T> CreateForbiddenResponseService<T>(string message = "Access forbidden")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = 403
            };
        }

        public ApiResponse<T> CreateConflictResponseService<T>(string message = "Resource conflict")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = 409
            };
        }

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
    }
}
