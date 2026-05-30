namespace UsersManagementMicroServiceApiNet.Application;

public interface IUserService
{
    Task<UserDTO?> GetUserByEmail(string email);
    Task<UserDTO?> Add(UserRegisterDTO userRegisterDTO);
    Task<IEnumerable<UserDTO>> GetAll();
    Task<UserDTO?> Delete(string email);
    Task<bool> ChangePassword(string email, ChangePasswordDTO changePasswordDTO);
    Task<UserDTO?> Update(string email, UpdateUserDTO updateDTO);
}
