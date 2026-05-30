namespace UsersManagementMicroServiceApiNet.Domain;

public class User
{
    public string Email { get; set; } = null!;
    public string? PhoneNumber { get; set; }
    public string Name { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public byte[]? Salt { get; set; }
    public UserRole Role { get; set; } = UserRole.Customer;
    public bool IsActive { get; set; } = true;
}
