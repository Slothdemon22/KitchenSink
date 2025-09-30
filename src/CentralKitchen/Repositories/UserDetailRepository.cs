using CentralKitchen.API.Data;
using CentralKitchen.Shared.Entity;

namespace CentralKitchen.API.Repositories
{
    public class UserDetailRepository : IUserDetailRepository
    {
        private readonly DataContext _context;

        public UserDetailRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<UserDetail> CreateUserDetailEntryAsync(UserDetail userDetail)
        {
            _context.UserDetails.Add(userDetail);
            await _context.SaveChangesAsync();
            return userDetail;
        }

        public UserDetail GetUserDetailEntry(string UserID)
        {
            var UserDetail = _context.UserDetails.FirstOrDefault(x => x.UserID == UserID);

            if (UserDetail == null)
            {
                throw new Exception("Invalid User ID");
            }
            return UserDetail;
        }
    }
}
