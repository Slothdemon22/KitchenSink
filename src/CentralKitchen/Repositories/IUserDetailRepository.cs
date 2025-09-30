using CentralKitchen.Shared.Entity;

namespace CentralKitchen.API.Repositories
{
    public interface IUserDetailRepository
    {
        public Task<UserDetail> CreateUserDetailEntryAsync(UserDetail userDetail);

        public UserDetail GetUserDetailEntry(string UserID);
    }
}
