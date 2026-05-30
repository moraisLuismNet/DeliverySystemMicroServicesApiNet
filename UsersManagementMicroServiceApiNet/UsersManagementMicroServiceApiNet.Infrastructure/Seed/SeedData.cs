using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.EntityFrameworkCore;
using UsersManagementMicroServiceApiNet.Domain;

namespace UsersManagementMicroServiceApiNet.Infrastructure.Seed;

public static class SeedData
{
    public static async Task InitializeAsync(UsersManagementContext context)
    {
        if (await context.Users.AnyAsync()) return;

        var salt = new byte[16];
        using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }

        var hash = Convert.ToBase64String(KeyDerivation.Pbkdf2(
            password: "123456",
            salt: salt,
            prf: KeyDerivationPrf.HMACSHA1,
            iterationCount: 10000,
            numBytesRequested: 32));

        context.Users.Add(new User
        {
            Email = "luis@mail.com",
            PhoneNumber = "+1234567890",
            Name = "Admin",
            PasswordHash = hash,
            Salt = salt,
            Role = UserRole.Admin,
            IsActive = true
        });

        await context.SaveChangesAsync();
    }
}
