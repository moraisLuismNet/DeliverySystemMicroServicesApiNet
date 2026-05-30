using OrdersMicroServiceApiNet.Application.DTOs;

namespace OrdersMicroServiceApiNet.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserDTO?> GetUserByEmail(string email);
    }
}
