using UsersManagementMicroServiceApiNet.Application;
using UsersManagementMicroServiceApiNet.Domain;

namespace UsersManagementMicroServiceApiNet.Infrastructure;

public class TokenService : ITokenService
{
    private readonly IUserRepository _userRepository;
    private readonly SecurityHelper _securityHelper;

    public TokenService(IUserRepository userRepository, SecurityHelper securityHelper)
    {
        _userRepository = userRepository;
        _securityHelper = securityHelper;
    }

    public async Task<LoginResponseDTO?> GenerateToken(UserLoginDTO user)
    {
        var userFromDb = await _userRepository.GetUserByEmail(user.Email);
        if (userFromDb == null)
        {
            return null;
        }

        if (!_securityHelper.VerifyPassword(user.Password, userFromDb.PasswordHash, userFromDb.Salt!))
        {
            return null;
        }

        var userDTO = userFromDb.ToDTO();
        var roles = new List<string> { userFromDb.Role.ToString() };

        var token = _securityHelper.GenerateJwtToken(userDTO, roles);

        return new LoginResponseDTO
        {
            Token = token,
            User = userDTO,
            Expiration = DateTime.UtcNow.AddHours(24)
        };
    }

    public bool ValidateToken(string token)
    {
        var principal = _securityHelper.ValidateToken(token);
        return principal != null;
    }

    public string? GetUserEmailFromToken(string token)
    {
        var principal = _securityHelper.ValidateToken(token);
        if (principal == null)
            return null;

        var emailClaim = principal.FindFirst(System.Security.Claims.ClaimTypes.Email);
        return emailClaim?.Value;
    }
}
