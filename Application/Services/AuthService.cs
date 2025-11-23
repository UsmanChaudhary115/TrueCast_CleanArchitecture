using Core.Entities;
using Infrastructure.Interfaces;
using System.Threading.Tasks;

namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;

        public AuthService(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        public async Task<bool> RegisterUserAsync(User user, string password)
        {
            return await _authRepository.RegisterUserAsync(user, password);
        }

        public async Task<bool> SignInAsync(string email, string password)
        {
            return await _authRepository.SignInAsync(email, password);
        }

        public async Task SignOutAsync()
        {
            await _authRepository.SignOutAsync();
        }
    }
}
