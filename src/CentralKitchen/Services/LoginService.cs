using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CentralKitchen.Shared.Entity;
using CentralKitchen.Shared.Models.Accounts;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace CentralKitchen.API.Services;

public class LoginService : ILoginService
{
    private readonly SignInManager<User> _signInManager;
    private readonly IConfiguration _configuration;
    private readonly UserManager<User> _userManager;

    public LoginService(SignInManager<User> signInManager, IConfiguration configuration, UserManager<User> userManager)
    {
        _signInManager = signInManager;
        _configuration = configuration;
        _userManager = userManager;
    }

    public async Task<LoginResponse> Login(LoginRequest request)
    {


        // Check if the input is an email address
        var isEmail = request.Username.Contains("@");
        

        
        // Fetch the user based on the input
        var user = isEmail
            ? await _userManager.FindByEmailAsync(request.Username)
            : await _userManager.FindByNameAsync(request.Username);
        
        if (user == null)
        {
            //return new LoginResponse(false, "User does not exist.");
            return new LoginResponse { IsSuccessful = false, Error = "User does not exist."};

        }
        
        var result = await _signInManager.PasswordSignInAsync(
            user.UserName, request.Password, false, false);
        
        if (!result.Succeeded)
        {
            // return new LoginResponse(false, "Email or password is incorrect.");
            return new LoginResponse { IsSuccessful = false, Error = "Email or password is incorrect."};
        }
        
        // var user = await _userManager.FindByNameAsync(request.Username);

        
        if (user.Active == false)
        {
            return new LoginResponse { IsSuccessful = false, Error = "User Account has been frozen. Contact Admin."};

        }
        
        if (user.Approved == false)
        {
            return new LoginResponse { IsSuccessful = false, Error = "User has not been approved yet. Contact Admin."};

        }
        
        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.NameIdentifier, user.Id)
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        
        
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["JwtSecurityKey"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiry = DateTime.Now.AddDays(
            Convert.ToInt32(_configuration["JwtExpiryInDays"]));

        var token = new JwtSecurityToken(
            issuer: _configuration["JwtIssuer"],
            audience: _configuration["JwtAudience"],
            claims: claims,
            expires: expiry,
            signingCredentials: creds
        );
        
        var jwt  = new JwtSecurityTokenHandler().WriteToken(token);
        
        // return new LoginResponse(true, Token: jwt);
        return new LoginResponse { IsSuccessful = true, Token = jwt};

        
    }
}