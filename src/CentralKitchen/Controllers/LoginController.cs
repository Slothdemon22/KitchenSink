using CentralKitchen.API.Services;
using CentralKitchen.Shared.Models.Accounts;
using Microsoft.AspNetCore.Mvc;

namespace CentralKitchen.API.Controllers;


[Route("api/[controller]")]
[ApiController]
public class LoginController : ControllerBase
{
    private readonly ILoginService _loginService;
    
    public LoginController(ILoginService loginService)
    {
        _loginService = loginService;
    }

    [HttpPost]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var result = await _loginService.Login(request);
        return Ok(result);
    }

    
}