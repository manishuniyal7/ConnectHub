using ConnectHub.API.DTOs;

namespace ConnectHub.API.Services;

public interface IAuthService
{
    Task RegisterAsync(RegisterRequest request);
}