using Core.Entities;

namespace Application.Services
{
    public interface IAuthService
    {
        Task<bool> RegisterUserAsync(User user, string password);
        Task<bool> SignInAsync(string email, string password);
        Task SignOutAsync();
    }
}