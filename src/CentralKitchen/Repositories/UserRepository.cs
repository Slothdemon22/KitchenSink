using CentralKitchen.API.Data;
using CentralKitchen.Shared.Entity;
using Microsoft.EntityFrameworkCore;

namespace CentralKitchen.API.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DataContext _Context;

        public UserRepository(DataContext Context)
        {
            _Context = Context;
        }
        public async Task<List<User>> GetUsersByUserNameAsync(string UserName)
        {
            var Results = await _Context.Users.Where(u => u.UserName!.StartsWith(UserName)).ToListAsync();
            return Results;
        }

        public async Task SetFirstTimeToFalseAsync(string UserID)
        {
            var User = await _Context.Users.FindAsync(UserID);
            if (User == null)
            {
                throw new Exception("UserID is invalid");
            }
            User.IsFirstTime = false;
            await _Context.SaveChangesAsync();
            return;

        }

        public async Task ApproveUserAsync(string UserID, string AdminID)
        {
            var User = await _Context.Users.FindAsync(UserID);
            var Admin = await _Context.Users.FindAsync(AdminID);

            if (User == null || Admin == null)
            {
                throw new Exception("UserID or AdminID is Invalid");
            }

            User.Approved = true;
            User.ApprovedBy = Admin.Id;
            User.ApprovedDate = DateTime.Now;
            await _Context.SaveChangesAsync();
            return;
        }

        public async Task FreezeUser(string UserID, string AdminID)
        {
            var User = await _Context.Users.FindAsync(UserID);
            var Admin = await _Context.Users.FindAsync(AdminID);

            if (User == null || Admin == null)
            {
                throw new Exception("UserID or AdminID is Invalid");
            }

            User.Active = false;
            User.FrozenBy = Admin.Id;
            User.FrozenDate = DateTime.Now;
            await _Context.SaveChangesAsync();
        }

        public async Task UnfreezeUser(string UserID)
        {
            var User = await _Context.Users.FindAsync(UserID);
            if (User == null)
            {
                throw new Exception("UserID or AdminID is Invalid");
            }

            User.Active = true;
            User.FrozenBy = null;
            User.FrozenDate = null;
            await _Context.SaveChangesAsync();
        }
    }
}
