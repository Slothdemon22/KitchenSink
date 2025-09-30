using CentralKitchen.API.Data;
using CentralKitchen.Shared.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CentralKitchen.API.Services;

public class AdminSetupService
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly DataContext _context;

    // Hardcoded admin credentials
    private const string ADMIN_USERNAME = "admin";
    private const string ADMIN_EMAIL = "admin@centralkitchen.com";
    private const string ADMIN_PASSWORD = "Admin123!@#";
    private const string ADMIN_ROLE = "Admin";

    public AdminSetupService(UserManager<User> userManager, RoleManager<IdentityRole> roleManager, DataContext context)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
    }

    public async Task EnsureAdminUserExistsAsync()
    {
        try
        {
            // Ensure Admin role exists
            if (!await _roleManager.RoleExistsAsync(ADMIN_ROLE))
            {
                await _roleManager.CreateAsync(new IdentityRole { Name = ADMIN_ROLE });
                Console.WriteLine($"Created {ADMIN_ROLE} role");
            }

            // Check if admin user already exists
            var adminUser = await _userManager.FindByNameAsync(ADMIN_USERNAME);
            
            if (adminUser == null)
            {
                // Create admin user
                adminUser = new User
                {
                    UserName = ADMIN_USERNAME,
                    Email = ADMIN_EMAIL,
                    EmailConfirmed = true,
                    Approved = true,
                    Active = true,
                    IsFirstTime = false
                };

                var result = await _userManager.CreateAsync(adminUser, ADMIN_PASSWORD);
                
                if (result.Succeeded)
                {
                    // Add admin role to user
                    await _userManager.AddToRoleAsync(adminUser, ADMIN_ROLE);
                    Console.WriteLine($"Admin user created successfully!");
                    Console.WriteLine($"Username: {ADMIN_USERNAME}");
                    Console.WriteLine($"Email: {ADMIN_EMAIL}");
                    Console.WriteLine($"Password: {ADMIN_PASSWORD}");
                }
                else
                {
                    Console.WriteLine($"Failed to create admin user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
            else
            {
                // Ensure admin user has the Admin role
                var roles = await _userManager.GetRolesAsync(adminUser);
                if (!roles.Contains(ADMIN_ROLE))
                {
                    await _userManager.AddToRoleAsync(adminUser, ADMIN_ROLE);
                    Console.WriteLine($"Added {ADMIN_ROLE} role to existing admin user");
                }

                // Ensure admin user is properly configured
                if (!adminUser.Approved || !adminUser.Active || !adminUser.EmailConfirmed)
                {
                    adminUser.Approved = true;
                    adminUser.Active = true;
                    adminUser.EmailConfirmed = true;
                    adminUser.IsFirstTime = false;
                    await _userManager.UpdateAsync(adminUser);
                    Console.WriteLine("Updated admin user configuration");
                }

                Console.WriteLine($"Admin user already exists!");
                Console.WriteLine($"Username: {ADMIN_USERNAME}");
                Console.WriteLine($"Email: {ADMIN_EMAIL}");
                Console.WriteLine($"Password: {ADMIN_PASSWORD}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error setting up admin user: {ex.Message}");
        }
    }
}
