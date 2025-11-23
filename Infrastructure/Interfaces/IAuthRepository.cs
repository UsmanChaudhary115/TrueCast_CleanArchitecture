using Core.Entities;

namespace Infrastructure.Interfaces
{
    public interface IAuthRepository
    {
        Task<bool> RegisterUserAsync(User user, string password);
        Task<bool> SignInAsync(string email, string password);
        Task SignOutAsync();
    }
}