using Domain.Entities;

namespace Application.Contracts
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllUsers();
        Task<User> GetUserById(int id);
        Task AddUser(User user);
        Task UpdateUser(User user);
        Task<User?> GetUserByEmail(string email);
        Task<User?> GetUserByToken(string token);
        Task<User?> GetUserByEmailIncludeDeleted(string email);
    }
}
