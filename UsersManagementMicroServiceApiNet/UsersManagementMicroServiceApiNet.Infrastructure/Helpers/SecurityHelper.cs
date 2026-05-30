using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UsersManagementMicroServiceApiNet.Application;
using UsersManagementMicroServiceApiNet.Domain;

namespace UsersManagementMicroServiceApiNet.Infrastructure;

public class SecurityHelper : IPasswordHasher
{
    private readonly IConfiguration _configuration;

    public SecurityHelper(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateJwtToken(dynamic user, List<string> roles)
    {
        var jwtKey = _configuration["JWTKey"];
        if (string.IsNullOrEmpty(jwtKey))
            throw new InvalidOperationException("JWT key not configured");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Email ?? string.Empty),
            new Claim(ClaimTypes.Name, user.Email ?? string.Empty),
            new Claim(ClaimTypes.Email, user.Email ?? string.Empty)
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(24),
            SigningCredentials = credentials,
            Issuer = "UsersManagementMicroServiceApiNet",
            Audience = "UsersManagementMicroServiceApiNet"
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);

        return tokenHandler.WriteToken(token);
    }

    public ClaimsPrincipal? ValidateToken(string token)
    {
        try
        {
            var jwtKey = _configuration["JWTKey"];
            if (string.IsNullOrEmpty(jwtKey))
                return null;

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ClockSkew = TimeSpan.Zero
            };

            var principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);
            return principal;
        }
        catch
        {
            return null;
        }
    }

    public HashResult HashPassword(string password)
    {
        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("Password cannot be null or empty");

        var salt = new byte[16];
        using (var random = System.Security.Cryptography.RandomNumberGenerator.Create())
        {
            random.GetBytes(salt);
        }

        return HashPassword(password, salt);
    }

    public HashResult HashPassword(string password, byte[] salt)
    {
        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("Password cannot be null or empty");

        if (salt == null || salt.Length == 0)
            throw new ArgumentException("Salt cannot be null or empty");

        var derivedKey = Microsoft.AspNetCore.Cryptography.KeyDerivation.KeyDerivation.Pbkdf2(
            password: password,
            salt: salt,
            prf: Microsoft.AspNetCore.Cryptography.KeyDerivation.KeyDerivationPrf.HMACSHA1,
            iterationCount: 10000,
            numBytesRequested: 32);

        var hash = Convert.ToBase64String(derivedKey);

        return new HashResult
        {
            Hash = hash,
            Salt = salt
        };
    }

    public bool VerifyPassword(string password, string storedHash, byte[] salt)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash) || salt == null)
            return false;

        try
        {
            var hashResult = HashPassword(password, salt);
            return hashResult.Hash == storedHash;
        }
        catch
        {
            return false;
        }
    }
}
