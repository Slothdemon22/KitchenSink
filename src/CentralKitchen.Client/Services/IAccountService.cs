using CentralKitchen.Shared.Entity;
using CentralKitchen.Shared.Models.Accounts;

namespace CentralKitchen.Client.Services;

public interface IAccountService
{
    event Action? OnChange;
    public List<User> Users { get; set; }
    public UserDetailReponse UserDetails { get; set; }
    Task GetUsers();
    Task FreezeUser(string userId);
    Task UnFreezeUser(string userId);
    Task ApproveUser(string userId);
    Task GetUserDetails(string userId);

}