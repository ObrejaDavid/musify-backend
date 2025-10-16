using Application.Contracts;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly MusifyDbContext _context;

        public UserRepository(MusifyDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllUsers()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User> GetUserById(int id)
        {
            return await _context.Users.FindAsync(id);

        }

        public async Task AddUser(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateUser(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

        }

        public async Task<User?> GetUserByToken(string token)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Token == token);

        }

        public async Task<User?> GetUserByEmailIncludeDeleted(string email)
        {
            return await _context.Users
               .IgnoreQueryFilters()
               .FirstOrDefaultAsync(u => u.Email == email);
        }

    }
}
