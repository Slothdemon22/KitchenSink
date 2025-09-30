using CentralKitchen.Shared.Models.Accounts;

namespace CentralKitchen.API.Services;

public interface ILoginService
{
    Task<LoginResponse> Login(LoginRequest request);
}