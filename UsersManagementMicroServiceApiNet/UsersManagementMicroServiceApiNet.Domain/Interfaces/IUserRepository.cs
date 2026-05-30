namespace UsersManagementMicroServiceApiNet.Domain;

public interface IUserRepository
{
    Task<User?> GetUserByEmail(string email);
    Task<bool> UserExists(string email);
    Task<IEnumerable<User>> GetAll();
    Task Add(User entity);
    void Update(User entity);
    void Delete(User entity);
    Task Save();
}
