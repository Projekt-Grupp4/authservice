using Presentation.Models;

namespace Presentation.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest req, bool autoLogin = true);
        Task<AuthResponse> LoginAsync(LoginRequest req);
    }
}

