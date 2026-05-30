using Microsoft.AspNetCore.Mvc;
using RestaurantsMicroServiceApiNet.Helpers;

namespace RestaurantsMicroServiceApiNet.Controllers
{
    /// <summary>
    /// Base controller providing common functionality and response handling
    /// </summary>
    public class BaseController : ControllerBase
    {
        protected readonly ResponseHelper _responseHelper;

        public BaseController(ResponseHelper responseHelper)
        {
            _responseHelper = responseHelper;
        }

        /// <summary>
        /// Gets the email of the currently authenticated user
        /// </summary>
        protected string? CurrentUserEmail => User.Identity?.Name;

        /// <summary>
        /// Helper to check if the current user is an admin
        /// </summary>
        protected bool IsAdmin => User.IsInRole("Admin");

        /// <summary>
        /// Executes a service action for reference types and returns a standardized API response.
        /// Handles null results by returning a 404 NotFound response.
        /// </summary>
        protected async Task<ActionResult<ApiResponse<T>>> ExecuteAsync<T>(Func<Task<T?>> action, string successMessage = "Operation successful")
        {
            try
            {
                var result = await action();
                
                if (result == null)
                    return NotFound(_responseHelper.CreateNotFoundResponseService<T>());
                
                return Ok(_responseHelper.CreateOkResponseService(result, successMessage));
            }
            catch (ArgumentException ex)
            {
                return NotFound(_responseHelper.CreateNotFoundResponseService<T>(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(_responseHelper.CreateBadRequestResponseService<T>(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, _responseHelper.CreateInternalServerErrorResponseService<T>(
                    message: "An unexpected error occurred", 
                    errors: new List<string> { ex.Message }));
            }
        }

        /// <summary>
        /// Executes a service action for value types (int, bool, etc.) and returns a standardized API response.
        /// </summary>
        protected async Task<ActionResult<ApiResponse<T>>> ExecuteValueAsync<T>(Func<Task<T>> action, string successMessage = "Operation successful") where T : struct
        {
            try
            {
                var result = await action();
                return Ok(_responseHelper.CreateOkResponseService(result, successMessage));
            }
            catch (ArgumentException ex)
            {
                return NotFound(_responseHelper.CreateNotFoundResponseService<T>(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(_responseHelper.CreateBadRequestResponseService<T>(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, _responseHelper.CreateInternalServerErrorResponseService<T>(
                    message: "An unexpected error occurred", 
                    errors: new List<string> { ex.Message }));
            }
        }

        /// <summary>
        /// Executes a service action that might return validation errors
        /// </summary>
        protected async Task<ActionResult<ApiResponse<T>>> ExecuteWithValidationAsync<T>(
            Func<Task<T?>> action, 
            List<string> serviceErrors, 
            string successMessage = "Operation successful")
        {
            try
            {
                var result = await action();
                
                if (serviceErrors.Count > 0)
                    return BadRequest(_responseHelper.CreateBadRequestResponseService<T>(serviceErrors));
                
                if (result == null)
                    return NotFound(_responseHelper.CreateNotFoundResponseService<T>());
                
                return Ok(_responseHelper.CreateOkResponseService(result, successMessage));
            }
            catch (ArgumentException ex)
            {
                return NotFound(_responseHelper.CreateNotFoundResponseService<T>(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(_responseHelper.CreateBadRequestResponseService<T>(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, _responseHelper.CreateInternalServerErrorResponseService<T>(
                    message: "An unexpected error occurred", 
                    errors: new List<string> { ex.Message }));
            }
        }

        /// <summary>
        /// Helper for Forbidden responses
        /// </summary>
        protected ActionResult Forbidden<T>(string message = "Access forbidden")
        {
            return StatusCode(403, _responseHelper.CreateForbiddenResponseService<T>(message));
        }

        /// <summary>
        /// Helper for Unauthorized responses
        /// </summary>
        protected ActionResult Unauthorized<T>(string message = "Unauthorized access")
        {
            return StatusCode(401, _responseHelper.CreateUnauthorizedResponseService<T>(message));
        }
    }
}
