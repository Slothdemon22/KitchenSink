using CentralKitchen.API.Services;
using CentralKitchen.Shared.Models.Accounts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CentralKitchen.Shared.Models;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Serilog;

namespace CentralKitchen.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountService _AccountService;
        private readonly IConfiguration _Configuration;

        public AccountsController(IAccountService accountService, IConfiguration configuration)
        {
            _AccountService = accountService;
            _Configuration = configuration;
        }


        [HttpPost("UserRegistration")]
        public async Task<ActionResult<AccountRegisterationResponse>> RegisterNewUser(
            AccountRegisterationRequest accountRegisterationRequest)
        {
            // try
            // {
            //     Dictionary<string, string> data = new()
            //     {
            //         { "secret", _Configuration.GetValue<string>("ReCaptcha:SecretKey")},
            //         { "response", accountRegisterationRequest.CaptchaResponse }
            //     };
            //
            //     var url = "https://www.google.com/recaptcha/api/siteverify";
            //     using HttpClient client = new HttpClient();
            //     using HttpContent formContent = new FormUrlEncodedContent(data);
            //     using HttpResponseMessage response = await client.PostAsync(url, formContent).ConfigureAwait(false);
            //     response.EnsureSuccessStatusCode();
            //
            //     string responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            //     
            //     ReCaptchaResponse? captchaResponse = JsonSerializer.Deserialize<ReCaptchaResponse>(responseContent);
            //
            //     if (captchaResponse.success)
            //     {
            //         return Ok(await _AccountService.RegisterAsync(accountRegisterationRequest));
            //     }
            //
            //     return BadRequest();
            //
            //     // return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            // }
            // catch (Exception Ex)
            // {
            //     return BadRequest(Ex.Message);
            // }


            if (accountRegisterationRequest.Question == "11")
            {
                return Ok(await _AccountService.RegisterAsync(accountRegisterationRequest));
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpGet("ConfirmEmail")]
        public async Task<ActionResult<EmailConfirmationResponse>> ConfirmEmail(string UserID, string UniqueUserCode)
        {
            if (UserID == null || UniqueUserCode == null)
            {
                return BadRequest(new EmailConfirmationResponse
                    { IsSuccessful = false, Error = "Invalid Email Confirmation URL" });
            }

            var result = await _AccountService.ConfirmEmailAsync(UserID, UniqueUserCode);

            if (result.IsSuccessful)
            {
                //Send User Credentials
                
                
                // Redirect to login page
                return Redirect($"https://www.{_Configuration.GetValue<string>("BaseUrl")}/login");
            }
    
            return Ok(new EmailConfirmationResponse
                { IsSuccessful = false, Error = "Email confirmation failed" });
        }

        [HttpPost("UserLogin")]
        public async Task<ActionResult<LoginResponse>> Login(LoginRequest LoginRequest)
        {
            return Ok(await _AccountService.LoginAsync(LoginRequest));
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin")]
        [HttpPut("ApproveUser")]
        public async Task<ActionResult<ApproveUserResponse>> ApproveUser(ApproveUserRequest accountRegisterationRequest)
        {
            var NameClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (NameClaim == null)
            {
                BadRequest("Logged out. Please Login again");
            }

            string AdminID = NameClaim!.Value;
            return Ok(await _AccountService.ApproveUserAsync(accountRegisterationRequest, AdminID));
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin")]
        [HttpPut("FreezeUser")]
        public async Task<ActionResult<FreezeUserResponse>> FreezeUser(FreezeUserRequest accountFreezeRequest)
        {
            var NameClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (NameClaim == null)
            {
                BadRequest("Logged out. Please Login again");
            }

            string AdminID = NameClaim!.Value;
            return Ok(await _AccountService.FreezeUserAsync(accountFreezeRequest, AdminID));
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin")]
        [HttpPut("UnfreezeUser")]
        public async Task<ActionResult<UnfreezeUserResponse>> UnFreezeUser(UnfreezeUserRequest accountUnfreezeRequest)
        {
            return Ok(await _AccountService.UnfreezeUserAsync(accountUnfreezeRequest));
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin")]
        [HttpGet("GetAllUser")]
        public async Task<ActionResult<AllUsersResponse>> GetAllUsers()
        {
            Log.Information("Get All Users Requested");
            return Ok(await _AccountService.GetAllUsersAsync());
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin")]
        [HttpGet("GetUserDetail/{UserID}")]
        public ActionResult<UserDetailReponse> GetUserDetail(string UserID)
        {
            return Ok(_AccountService.GetUserDetail(UserID));
        }
    }
}