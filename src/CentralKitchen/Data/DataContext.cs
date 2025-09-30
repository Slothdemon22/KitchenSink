using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CentralKitchen.Shared.Entity;

namespace CentralKitchen.API.Data
{
    public class DataContext : IdentityDbContext<User>

    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {

        }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Appointment>().Navigation(c => c.User).AutoInclude();

        }

        public DbSet<UserDetail> UserDetails { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
    }
}
