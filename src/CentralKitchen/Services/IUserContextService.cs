using CentralKitchen.Shared.Entity;

namespace CentralKitchen.API.Services;

public interface IUserContextService
{
    string? GetUserId();
    Task<User?> GetUserAsync();
}