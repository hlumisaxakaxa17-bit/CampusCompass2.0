using Microsoft.EntityFrameworkCore;
using NMU.Core.Entities;
using NMU.Core.Interfaces.Repositories;
using NMU.Infrastructure.Data;

namespace NMU.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> GetByStudentNumberAsync(string studentNumber)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.StudentNumber == studentNumber);
    }

    public async Task<User> AddAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return user;
    }
}
