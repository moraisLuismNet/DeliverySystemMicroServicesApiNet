using UsersManagementMicroServiceApiNet.Domain;

namespace UsersManagementMicroServiceApiNet.Application;

public static class MappingExtensions
{
    public static UserDTO ToDTO(this User user)
    {
        if (user == null) return null!;
        return new UserDTO
        {
            Email = user.Email,
            Name = user.Name,
            PhoneNumber = user.PhoneNumber,
            Role = user.Role.ToString(),
            IsActive = user.IsActive
        };
    }

    public static User ToEntity(this UserRegisterDTO dto)
    {
        if (dto == null) return null!;
        return new User
        {
            Email = dto.Email,
            Name = dto.Name,
            PhoneNumber = dto.PhoneNumber,
            Role = UserRole.Customer,
            IsActive = true
        };
    }
}
