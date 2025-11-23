using Core.Entities;

namespace Application.Services
{
    public interface IUserService
    {
        Task<User> GetUserByEmailAsync(string email);
        Task<User> GetUserByIdAsync(string id);
        Task<bool> UpdateUserAsync(User user);
    }
}