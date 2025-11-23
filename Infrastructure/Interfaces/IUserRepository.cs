using Core.Entities;
namespace Infrastructure.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetUserByEmailAsync(string email);
        Task<User> GetUserByIdAsync(string id);
        Task<bool> UpdateUserAsync(User user);
    }
}