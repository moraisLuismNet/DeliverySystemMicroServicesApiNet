using Microsoft.EntityFrameworkCore;
using UsersManagementMicroServiceApiNet.Domain;

namespace UsersManagementMicroServiceApiNet.Infrastructure;

public class UserRepository : IUserRepository
{
    private readonly UsersManagementContext _context;

    public UserRepository(UsersManagementContext context)
    {
        _context = context;
    }

    public async Task Add(User entity)
    {
        await _context.Users.AddAsync(entity);
    }

    public void Update(User entity)
    {
        _context.Users.Update(entity);
    }

    public void Delete(User entity)
    {
        _context.Users.Remove(entity);
    }

    public async Task Save()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<User>> GetAll()
    {
        return await _context.Users.AsNoTracking().ToListAsync();
    }

    public async Task<User?> GetUserByEmail(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<bool> UserExists(string email)
    {
        return await _context.Users.AnyAsync(u => u.Email == email);
    }
}
