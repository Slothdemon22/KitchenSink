using CentralKitchen.Shared.Models.Accounts;

namespace CentralKitchen.Client.Services;

public interface IAuthService
{
    Task Register(AccountRegisterationRequest request);
    Task Login(LoginRequest request);
    Task Logout();
}