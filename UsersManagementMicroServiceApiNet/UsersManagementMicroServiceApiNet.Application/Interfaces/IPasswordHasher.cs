using UsersManagementMicroServiceApiNet.Domain;

namespace UsersManagementMicroServiceApiNet.Application;

public interface IPasswordHasher
{
    HashResult HashPassword(string password);
    bool VerifyPassword(string password, string storedHash, byte[] salt);
}
