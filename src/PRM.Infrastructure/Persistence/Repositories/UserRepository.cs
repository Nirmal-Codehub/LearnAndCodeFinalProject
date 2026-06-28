using Microsoft.EntityFrameworkCore;
using PRM.Domain.Entities;
using PRM.Domain.Interfaces.Repositories;
using PRM.Infrastructure.Persistence;

namespace PRM.Infrastructure.Persistence.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    public async Task<User?> GetByUsernameAsync(string username) =>
        await _dbSet.FirstOrDefaultAsync(u => u.Username == username);

    public async Task<bool> IsUsernameUniqueAsync(string username) =>
        !await _dbSet.AnyAsync(u => u.Username == username);

    public async Task<bool> IsEmailUniqueAsync(string email) =>
        !await _dbSet.AnyAsync(u => u.Email == email);
}
