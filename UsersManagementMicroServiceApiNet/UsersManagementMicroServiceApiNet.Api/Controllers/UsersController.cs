using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UsersManagementMicroServiceApiNet.Application;
using UsersManagementMicroServiceApiNet.Helpers;

namespace UsersManagementMicroServiceApiNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : BaseController
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService, ResponseHelper responseHelper)
            : base(responseHelper)
        {
            _userService = userService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<IEnumerable<UserDTO>>>> GetAll()
        {
            return await ExecuteAsync(async () => (IEnumerable<UserDTO>?)await _userService.GetAll(), "Users retrieved successfully");
        }

        [HttpGet("{email}")]
        public async Task<ActionResult<ApiResponse<UserDTO>>> GetByEmail(string email)
        {
            return await ExecuteAsync(() => _userService.GetUserByEmail(email), "User retrieved successfully");
        }

        [HttpDelete("{email}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<UserDTO>>> Delete(string email)
        {
            return await ExecuteAsync(() => _userService.Delete(email), "User deleted successfully");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<UserDTO>>> Create([FromBody] UserRegisterDTO dto)
        {
            return await ExecuteAsync(() => _userService.Add(dto), "User created successfully");
        }

        [HttpPut("{email}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<UserDTO>>> Update(string email, [FromBody] UpdateUserDTO dto)
        {
            return await ExecuteAsync(() => _userService.Update(email, dto), "User updated successfully");
        }
    }
}
