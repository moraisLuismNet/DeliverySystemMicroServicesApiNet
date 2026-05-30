using CartMicroServiceApiNet.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace CartMicroServiceApiNet.Controllers
{
    public class BaseController : ControllerBase
    {
        protected readonly ResponseHelper _responseHelper;

        public BaseController(ResponseHelper responseHelper)
        {
            _responseHelper = responseHelper;
        }

        protected string? CurrentUserEmail => User.Identity?.Name;

        protected bool IsAdmin => User.IsInRole("Admin");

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

        protected ActionResult Forbidden<T>(string message = "Access forbidden")
        {
            return StatusCode(403, _responseHelper.CreateForbiddenResponseService<T>(message));
        }

        protected ActionResult Unauthorized<T>(string message = "Unauthorized access")
        {
            return StatusCode(401, _responseHelper.CreateUnauthorizedResponseService<T>(message));
        }
    }
}
