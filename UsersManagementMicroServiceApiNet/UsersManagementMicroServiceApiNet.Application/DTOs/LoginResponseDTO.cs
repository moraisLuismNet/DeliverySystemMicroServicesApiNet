namespace UsersManagementMicroServiceApiNet.Application;

public class LoginResponseDTO
{
    public string Token { get; set; } = null!;
    public UserDTO User { get; set; } = null!;
    public DateTime Expiration { get; set; }
}
