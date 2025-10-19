using Domain.Entities;

namespace Application.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllUsers();
        Task<User> GetUserById(int id);
        Task CreateUser(User user);
        Task UpdateUser(User user);
        Task DeleteUser(int userid);
        Task<User?> GetUserByEmail(string email);
        Task ChangePassword(int userId, string currentPassword, string newPassword);
        Task<string?> GeneratePasswordResetToken(string email);
        Task<bool> ResetPassword(string token, string newPassword);
        Task ChangeUserRole(int userId, string newRole);
        Task DeactivateUser(int userId);
        Task ActivateUser(int userId);
        Task<User?> GetUserByEmailIncludeDeleted(string email);


    }
}
