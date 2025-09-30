using CentralKitchen.Shared.Entity;

namespace CentralKitchen.API.Repositories
{
    public interface IUserRepository
    {
        Task<List<User>> GetUsersByUserNameAsync(string UserName);

        Task SetFirstTimeToFalseAsync(string UserID);
    
        Task ApproveUserAsync(string UserID, string AdminID);

        Task FreezeUser(string UserID, string AdminID);
    
        Task UnfreezeUser(string UserID);
    }
}
