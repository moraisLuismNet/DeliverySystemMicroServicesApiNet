using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using UsersManagementMicroServiceApiNet.Application;
using UsersManagementMicroServiceApiNet.Domain;
using UsersManagementMicroServiceApiNet.Infrastructure;

namespace UsersManagementMicroServiceApiNet.UnitTests.Services;

public class TokenServiceTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly TokenService _tokenService;

    public TokenServiceTests()
    {
        var configData = new Dictionary<string, string?>
        {
            { "JWTKey", "ThisIsATestKeyThatIsLongEnoughForHmacSha256!@#$" }
        };
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configData)
            .Build();

        var securityHelper = new SecurityHelper(configuration);
        _tokenService = new TokenService(_userRepositoryMock.Object, securityHelper);
    }

    [Fact]
    public async Task GenerateToken_WithValidCredentials_ReturnsToken()
    {
        var loginDto = new UserLoginDTO { Email = "test@test.com", Password = "password123" };
        var user = new User
        {
            Email = "test@test.com",
            Name = "Test User",
            PasswordHash = "hashedPassword",
            Salt = new byte[16],
            Role = UserRole.Customer,
            IsActive = true
        };

        // Hash a known password to get the correct hash+salt for verification
        var securityHelper = new SecurityHelper(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "JWTKey", "ThisIsATestKeyThatIsLongEnoughForHmacSha256!@#$" }
            })
            .Build());
        var hashResult = securityHelper.HashPassword("password123");
        user.PasswordHash = hashResult.Hash;
        user.Salt = hashResult.Salt;

        _userRepositoryMock.Setup(x => x.GetUserByEmail("test@test.com")).ReturnsAsync(user);

        var result = await _tokenService.GenerateToken(loginDto);

        result.Should().NotBeNull();
        result!.Token.Should().NotBeNullOrEmpty();
        result.User.Should().NotBeNull();
        result.User.Email.Should().Be("test@test.com");
    }

    [Fact]
    public async Task GenerateToken_WithInvalidPassword_ReturnsNull()
    {
        var loginDto = new UserLoginDTO { Email = "test@test.com", Password = "wrongpassword" };
        var user = new User
        {
            Email = "test@test.com",
            Name = "Test User",
            PasswordHash = "someHash",
            Salt = new byte[16],
            Role = UserRole.Customer,
            IsActive = true
        };
        _userRepositoryMock.Setup(x => x.GetUserByEmail("test@test.com")).ReturnsAsync(user);

        var result = await _tokenService.GenerateToken(loginDto);

        result.Should().BeNull();
    }
}
