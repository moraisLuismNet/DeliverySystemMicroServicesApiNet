using FluentAssertions;
using Moq;
using UsersManagementMicroServiceApiNet.Application;
using UsersManagementMicroServiceApiNet.Domain;

namespace UsersManagementMicroServiceApiNet.UnitTests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly Mock<IPasswordHasher> _passwordHasherMock = new();
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _userService = new UserService(_userRepositoryMock.Object, _passwordHasherMock.Object);
    }

    [Fact]
    public async Task GetUserByEmail_WithExistingUser_ReturnsUser()
    {
        var email = "test@test.com";
        var user = new User
        {
            Email = email,
            Name = "Test User",
            PhoneNumber = "123456789",
            PasswordHash = "hash",
            Salt = new byte[] { 1, 2, 3 },
            Role = UserRole.Customer,
            IsActive = true
        };
        _userRepositoryMock.Setup(x => x.GetUserByEmail(email)).ReturnsAsync(user);

        var result = await _userService.GetUserByEmail(email);

        result.Should().NotBeNull();
        result!.Email.Should().Be(email);
        result.Name.Should().Be("Test User");
    }

    [Fact]
    public async Task GetUserByEmail_WithNonExistingUser_ReturnsNull()
    {
        var email = "nonexistent@test.com";
        _userRepositoryMock.Setup(x => x.GetUserByEmail(email)).ReturnsAsync((User?)null);

        var result = await _userService.GetUserByEmail(email);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAll_ReturnsAllUsers()
    {
        var users = new List<User>
        {
            new() { Email = "user1@test.com", Name = "User 1", PasswordHash = "hash1", Role = UserRole.Customer, IsActive = true },
            new() { Email = "user2@test.com", Name = "User 2", PasswordHash = "hash2", Role = UserRole.Admin, IsActive = true }
        };
        _userRepositoryMock.Setup(x => x.GetAll()).ReturnsAsync(users);

        var result = await _userService.GetAll();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task Add_WithNewEmail_CreatesUser()
    {
        var registerDto = new UserRegisterDTO
        {
            Email = "new@test.com",
            Name = "New User",
            PhoneNumber = "987654321",
            Password = "password123"
        };
        var hashResult = new HashResult { Hash = "hashedPassword", Salt = new byte[] { 4, 5, 6 } };

        _userRepositoryMock.Setup(x => x.UserExists(registerDto.Email)).ReturnsAsync(false);
        _passwordHasherMock.Setup(x => x.HashPassword(registerDto.Password)).Returns(hashResult);

        var result = await _userService.Add(registerDto);

        result.Should().NotBeNull();
        result!.Email.Should().Be("new@test.com");
        result.Name.Should().Be("New User");
        _userRepositoryMock.Verify(x => x.Add(It.Is<User>(u => u.Email == "new@test.com")), Times.Once);
        _userRepositoryMock.Verify(x => x.Save(), Times.Once);
    }

    [Fact]
    public async Task Delete_WithValidEmail_DeletesUser()
    {
        var email = "test@test.com";
        var user = new User
        {
            Email = email,
            Name = "Test User",
            PasswordHash = "hash",
            Role = UserRole.Customer,
            IsActive = true
        };
        _userRepositoryMock.Setup(x => x.GetUserByEmail(email)).ReturnsAsync(user);

        var result = await _userService.Delete(email);

        result.Should().NotBeNull();
        result!.Email.Should().Be(email);
        _userRepositoryMock.Verify(x => x.Delete(user), Times.Once);
        _userRepositoryMock.Verify(x => x.Save(), Times.Once);
    }
}
