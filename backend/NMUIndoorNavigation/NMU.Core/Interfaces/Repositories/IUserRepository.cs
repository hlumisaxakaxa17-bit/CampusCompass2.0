using NMU.Core.Entities;

namespace NMU.Core.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);

    Task<User?> GetByStudentNumberAsync(string studentNumber);

    Task<User> AddAsync(User user);
}
