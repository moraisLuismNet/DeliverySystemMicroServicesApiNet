using UsersManagementMicroServiceApiNet.Domain;

namespace UsersManagementMicroServiceApiNet.Application;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<UserDTO?> GetUserByEmail(string email)
    {
        var user = await _userRepository.GetUserByEmail(email);
        return user?.ToDTO();
    }

    public async Task<UserDTO?> Add(UserRegisterDTO userRegisterDTO)
    {
        if (await _userRepository.UserExists(userRegisterDTO.Email))
        {
            return null;
        }

        var hashResult = _passwordHasher.HashPassword(userRegisterDTO.Password);

        var role = userRegisterDTO.Role != null && Enum.TryParse<UserRole>(userRegisterDTO.Role, true, out var parsedRole)
            ? parsedRole : UserRole.Customer;

        var user = new User
        {
            Email = userRegisterDTO.Email,
            Name = userRegisterDTO.Name,
            PhoneNumber = userRegisterDTO.PhoneNumber,
            PasswordHash = hashResult.Hash,
            Salt = hashResult.Salt,
            Role = role,
            IsActive = true
        };

        await _userRepository.Add(user);
        await _userRepository.Save();

        return user.ToDTO();
    }

    public async Task<IEnumerable<UserDTO>> GetAll()
    {
        var users = await _userRepository.GetAll();
        return users.Select(u => u.ToDTO());
    }

    public async Task<UserDTO?> Delete(string email)
    {
        var user = await _userRepository.GetUserByEmail(email);
        if (user == null)
            return null;

        _userRepository.Delete(user);
        await _userRepository.Save();

        return user.ToDTO();
    }

    public async Task<bool> ChangePassword(string email, ChangePasswordDTO changePasswordDTO)
    {
        var user = await _userRepository.GetUserByEmail(email);

        if (user == null)
        {
            return false;
        }

        if (!_passwordHasher.VerifyPassword(changePasswordDTO.CurrentPassword, user.PasswordHash, user.Salt!))
        {
            return false;
        }

        var newHashResult = _passwordHasher.HashPassword(changePasswordDTO.NewPassword);

        user.PasswordHash = newHashResult.Hash;
        user.Salt = newHashResult.Salt;

        _userRepository.Update(user);
        await _userRepository.Save();

        return true;
    }

    public async Task<UserDTO?> Update(string email, UpdateUserDTO updateDTO)
    {
        var user = await _userRepository.GetUserByEmail(email);
        if (user == null)
            return null;

        user.Name = updateDTO.Name;
        user.PhoneNumber = updateDTO.PhoneNumber;
        user.Role = Enum.TryParse<UserRole>(updateDTO.Role, true, out var role) ? role : user.Role;
        user.IsActive = updateDTO.IsActive;

        _userRepository.Update(user);
        await _userRepository.Save();

        return user.ToDTO();
    }
}
