using System;
using System.Collections.Generic;
using System.Text;
using NMU.Core.Entities;

namespace NMU.Core.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);

    Task<User> AddAsync(User user);
}
