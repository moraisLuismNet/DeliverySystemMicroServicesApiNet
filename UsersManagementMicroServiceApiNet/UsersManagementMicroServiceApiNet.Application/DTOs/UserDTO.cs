namespace UsersManagementMicroServiceApiNet.Application;

public class UserDTO
{
    public string Email { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? PhoneNumber { get; set; }
    public string Role { get; set; } = null!;
    public bool IsActive { get; set; }
}
