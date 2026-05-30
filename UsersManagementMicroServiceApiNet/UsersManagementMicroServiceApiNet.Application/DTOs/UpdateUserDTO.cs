namespace UsersManagementMicroServiceApiNet.Application;

public class UpdateUserDTO
{
    public string Name { get; set; } = null!;
    public string? PhoneNumber { get; set; }
    public string Role { get; set; } = null!;
    public bool IsActive { get; set; }
}
