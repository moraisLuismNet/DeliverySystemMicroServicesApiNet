using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UsersManagementMicroServiceApiNet.Application;
using UsersManagementMicroServiceApiNet.Application.Interfaces;
using UsersManagementMicroServiceApiNet.Helpers;

namespace UsersManagementMicroServiceApiNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : BaseController
    {
        private readonly IUserService _userService;
        private readonly ITokenService _tokenService;
        private readonly IOpenWAService _openwaService;

        public AuthController(IUserService userService, ITokenService tokenService, IOpenWAService openwaService, ResponseHelper responseHelper)
            : base(responseHelper)
        {
            _userService = userService;
            _tokenService = tokenService;
            _openwaService = openwaService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<LoginResponseDTO>>> Login([FromBody] UserLoginDTO dto)
        {
            try
            {
                var result = await _tokenService.GenerateToken(dto);
                if (result == null)
                    return Unauthorized<LoginResponseDTO>("Invalid credentials");
                return Ok(_responseHelper.CreateOkResponseService(result, "Login successful"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, _responseHelper.CreateInternalServerErrorResponseService<LoginResponseDTO>(
                    message: "An unexpected error occurred",
                    errors: new List<string> { ex.Message }));
            }
        }

        [HttpPost("register")]
        public async Task<ActionResult<ApiResponse<UserDTO>>> Register([FromBody] UserRegisterDTO dto)
        {
            try
            {
                var result = await _userService.Add(dto);
                if (result == null)
                    return BadRequest(_responseHelper.CreateBadRequestResponseService<UserDTO>("User already exists"));
                return Ok(_responseHelper.CreateCreatedResponseService(result, "Registration successful"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, _responseHelper.CreateInternalServerErrorResponseService<UserDTO>(
                    message: "An unexpected error occurred",
                    errors: new List<string> { ex.Message }));
            }
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<ActionResult<ApiResponse<object>>> ChangePassword([FromBody] ChangePasswordDTO dto)
        {
            var email = CurrentUserEmail;
            if (string.IsNullOrEmpty(email))
                return Unauthorized<object>("User not authenticated");

            var result = await _userService.ChangePassword(email, dto);
            if (!result)
                return BadRequest(_responseHelper.CreateBadRequestResponseService<object>("Password change failed"));
            return Ok(_responseHelper.CreateOkResponseService<object>(null!, "Password changed successfully"));
        }

        [Authorize]
        [HttpPost("session/reset")]
        public async Task<ActionResult<ApiResponse<object>>> ResetSession([FromBody] ResetSessionDTO dto)
        {
            var success = await _openwaService.ResetSession(dto.SessionId);
            if (!success)
                return BadRequest(_responseHelper.CreateBadRequestResponseService<object>("Failed to reset session"));
            return Ok(_responseHelper.CreateOkResponseService<object>(null!, "Session reset successfully"));
        }

        [Authorize]
        [HttpGet("session/status")]
        public async Task<ActionResult<ApiResponse<object>>> GetSessionStatus()
        {
            var email = CurrentUserEmail;
            if (string.IsNullOrEmpty(email))
                return Unauthorized<object>("User not authenticated");

            var sessionId = await _openwaService.CreateSession(email);
            if (sessionId == null)
                return Ok(_responseHelper.CreateOkResponseService<object>(new { status = "unknown", phone = (string?)null }, "No session available"));

            var (status, phone) = await _openwaService.GetSessionStatus(sessionId);
            return Ok(_responseHelper.CreateOkResponseService<object>(new { status, phone }, "Session status retrieved successfully"));
        }

        [Authorize]
        [HttpGet("qr/current")]
        public async Task<ActionResult<ApiResponse<object>>> GetCurrentQrCode()
        {
            var email = CurrentUserEmail;
            if (string.IsNullOrEmpty(email))
                return Unauthorized<object>("User not authenticated");

            var sessionId = await _openwaService.CreateSession(email);
            if (sessionId == null)
                return StatusCode(500, _responseHelper.CreateInternalServerErrorResponseService<object>("Failed to create WhatsApp session"));

            await _openwaService.StartSession(sessionId);

            var qr = await _openwaService.GetQrCode(sessionId);
            if (qr == null)
                return NotFound(_responseHelper.CreateNotFoundResponseService<object>("QR code not found"));
            return Ok(_responseHelper.CreateOkResponseService<object>(new { qrCode = qr }, "QR code retrieved successfully"));
        }

        [Authorize]
        [HttpGet("qr/{sessionId}")]
        public async Task<ActionResult<ApiResponse<object>>> GetQrCode(string sessionId)
        {
            var qr = await _openwaService.GetQrCode(sessionId);
            if (qr == null)
                return NotFound(_responseHelper.CreateNotFoundResponseService<object>("QR code not found"));
            return Ok(_responseHelper.CreateOkResponseService<object>(new { qrCode = qr }, "QR code retrieved successfully"));
        }
    }
}
