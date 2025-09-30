using CentralKitchen.API.Repositories;
using CentralKitchen.Shared.Entity;
using CentralKitchen.Shared.Models.Accounts;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Web;

namespace CentralKitchen.API.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<User> _UserManger;
        private readonly IUserRepository _UserRepository;
        private readonly IUserDetailRepository _UserDetailRepository;
        private readonly IEmail _Email;
        private readonly SignInManager<User> _SignInManager;
        private readonly IConfiguration _Configuration;
        private readonly RoleManager<IdentityRole> _RoleManager;

        public AccountService(UserManager<User> userManger, IUserRepository userRepository,
            IUserDetailRepository userDetail, IEmail email, SignInManager<User> signinManager,
            IConfiguration configuration, RoleManager<IdentityRole> roleManager)
        {
            _UserManger = userManger;
            _UserRepository = userRepository;
            _UserDetailRepository = userDetail;
            _Email = email;
            _SignInManager = signinManager;
            _Configuration = configuration;
            _RoleManager = roleManager;
        }

        public async Task<AccountRegisterationResponse> RegisterAsync(AccountRegisterationRequest ClientRequest)
        {
            //Generate Username and password
            string PossibleUserName = ClientRequest.ContactName;
            string UserName;
            try
            {
                UserName = await CreateUserName(PossibleUserName);
            }
            catch (Exception)
            {
                AccountRegisterationResponse result = new AccountRegisterationResponse
                {
                    IsSuccessful = false,
                    Errors = [$"Unable to create Username from Contact Name {ClientRequest.ContactName}"]
                };
                return result;
            }

            string Password = GeneratePassword();

            //Create User in Identity Table
            var NewUser = new User { UserName = UserName, Email = ClientRequest.EmailAddress, Approved = false };
            var UserResult = await _UserManger.CreateAsync(NewUser, Password);

            if (!UserResult.Succeeded)
            {
                var errors = UserResult.Errors.Select(d => d.Description);
                return new AccountRegisterationResponse { IsSuccessful = false, Errors = errors };
            }

            //Add User to User Role
            await AssignRole(NewUser, RoleName: "User");

            string UserID = NewUser.Id;

            //Create UserDetail Entry in UserDetail Table
            UserDetail NewUserDetails = new UserDetail
            {
                UserID = UserID,
                BusinessName = ClientRequest.BusinessName,
                TypeOfBusiness = ClientRequest.TypeOfBusiness,
                SubTypeOfBusiness = ClientRequest.TypeOfBusiness,
                PreferredLocation = ClientRequest.PreferredLocation,
                ContactName = ClientRequest.ContactName,
                ContactTitle = ClientRequest.ContactTitle,
                TypeOfProperty = ClientRequest.TypeOfProperty,
                Street = ClientRequest.Street,
                City = ClientRequest.City,
                State = ClientRequest.State,
                ZipCode = ClientRequest.ZipCode,
                MobileNumber = ClientRequest.MobileNumber,
                BusinessPhoneNumber = ClientRequest.BusinessPhoneNumber,
                BusinessFaxNumber = ClientRequest.BusinessFaxNumber,
                Website = ClientRequest.Website,
                Comments = ClientRequest.Comments,
            };

            var UserDetailResult = await _UserDetailRepository.CreateUserDetailEntryAsync(NewUserDetails);


            //TODO: Add exception handling in case the registration has not been added in the db
            //Send Email
            _Email.SendRegisterEmail(ClientRequest.EmailAddress, "Central Kitchen - Registration Successful",
                "You have successfully registered your account. Please wait for the admin approval", ClientRequest);


            return new AccountRegisterationResponse { IsSuccessful = true, Errors = [] };
        }

        public async Task<string> CreateUserName(string PossibleUserName)
        {
            //Only keep alphabets
            PossibleUserName = new string(PossibleUserName.ToLower().Where(char.IsLetter).ToArray());
            if (PossibleUserName == "")
            {
                throw new Exception("Unable to Create UserName");
            }

            //Get all Usernames starting with PossibleUsername from DB
            List<User> ExistingUsers = await _UserRepository.GetUsersByUserNameAsync(PossibleUserName);

            //Find the first possible open username.
            if (ExistingUsers.Count == 0)
            {
                return PossibleUserName;
            }
            else
            {
                string NewPossibleUserName = PossibleUserName + $"{ExistingUsers.Count}";
                //Ensure Generate Username doesnot exist in table
                if (ExistingUsers.FirstOrDefault(u => u.UserName == NewPossibleUserName) == null)
                {
                    return NewPossibleUserName;
                }
            }

            throw new Exception("Unable to Create UserName");
        }

        public string GeneratePassword()
        {
            return "aABC123!!!";
        }

        public async Task AssignRole(User User, string RoleName)
        {
            //If Role doesn't exists create the role
            if (!await _RoleManager.RoleExistsAsync(RoleName))
            {
                var NewRole = new IdentityRole { Name = RoleName };
                await _RoleManager.CreateAsync(NewRole);
            }

            //Add user to role
            await _UserManger.AddToRoleAsync(User, RoleName);
        }

        public async Task<EmailConfirmationResponse> ConfirmEmailAsync(string UserID, string UniqueUserCode)
        {
            //Get User object from DB
            var User = await _UserManger.FindByIdAsync(UserID);

            if (User == null)
            {
                return new EmailConfirmationResponse { IsSuccessful = false, Error = "Invalid Email Parameters" };
            }

            //Decode Unique User Code
            var DecodedUniqueUserCode = HttpUtility.HtmlDecode(UniqueUserCode);

            //Confirm User's Email
            var Result = await _UserManger.ConfirmEmailAsync(User, DecodedUniqueUserCode);
            if (Result.Succeeded)
            {
                
                try
                {
                    await _Email.SendCredentialsEmail(User.Email, "Central Kitchen - User Credentials", "", User.UserName);
                }
                catch (Exception)
                {
                    throw new Exception("Credential Email Failed");
                }
                

                return new EmailConfirmationResponse { IsSuccessful = true };
            }
            else
            {
                return new EmailConfirmationResponse { IsSuccessful = false, Error = "Invalid Email Parameters" };
            }
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest ClientRequest)
        {
            //Use Identity method to check username and password
            var result =
                await _SignInManager.PasswordSignInAsync(ClientRequest.Username, ClientRequest.Password, false, false);
            if (!result.Succeeded)
            {
                return new LoginResponse { IsSuccessful = false, Error = "Email or Password is wrong." };
            }

            //Check User has been approved
            var User = await _UserManger.FindByNameAsync(ClientRequest.Username);

            //This if condition should never be fulfilled
            if (User == null)
            {
                return new LoginResponse { IsSuccessful = false, Error = "User doesn't exists." };
            }

            if (User.EmailConfirmed == false)
            {
                return new LoginResponse { IsSuccessful = false, Error = "Email is unconfirmed." };
            }

            if (User.Approved == false)
            {
                return new LoginResponse
                    { IsSuccessful = false, Error = "Account Creation request not approved by Admin." };
            }

            if (User.Active == false)
            {
                return new LoginResponse { IsSuccessful = false, Error = "Your account has been deactived by Admin." };
            }

            //Generate Claims
            var Roles = await _UserManger.GetRolesAsync(User);
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, ClientRequest.Username),
                new Claim(ClaimTypes.NameIdentifier, User.Id),
                new Claim(type: "isFirstTime", Convert.ToString(User.IsFirstTime))
            };
            claims.AddRange(Roles.Select(role => new Claim(ClaimTypes.Role, role)));

            //Get JWT Security Key and Create new signed credentials
            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_Configuration["JwtSecurityKey"]!));
            var Creds = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);

            //Create JWT Token
            var Expiry = DateTime.Now.AddDays(Convert.ToInt32(_Configuration["JwtExpiryInDays"]));
            var Token = new JwtSecurityToken(
                issuer: _Configuration["JwtIssuer"],
                audience: _Configuration["JwtAudience"],
                claims: claims,
                expires: Expiry,
                signingCredentials: Creds
            );
            var JWT = new JwtSecurityTokenHandler().WriteToken(Token);

            //Return JWT Token in response
            return new LoginResponse { IsSuccessful = true, Error = null, Token = JWT };
        }

        public async Task<ChangePasswordResponse> ChangePasswordAsync(ChangePasswordRequest Request)
        {
            var User = await _UserManger.FindByNameAsync(Request.Username);
            if (User == null)
            {
                return new ChangePasswordResponse
                    { IsSuccessful = false, Errors = [$"The User with Username {Request.Username} does not exists."] };
            }

            if (User.EmailConfirmed == false)
            {
                return new ChangePasswordResponse { IsSuccessful = false, Errors = ["Email is unconfirmed."] };
            }

            if (User.Approved == false)
            {
                return new ChangePasswordResponse
                    { IsSuccessful = false, Errors = ["Account Creation request not approved by Admin."] };
            }

            if (User.Active == false)
            {
                return new ChangePasswordResponse
                    { IsSuccessful = false, Errors = ["Your account has been deactived by Admin."] };
            }

            var Result = await _UserManger.ChangePasswordAsync(User, Request.OldPassword, Request.NewPassword);

            if (!Result.Succeeded)
            {
                var Errors = Result.Errors.Select(d => d.Description);
                return new ChangePasswordResponse { IsSuccessful = false, Errors = Errors };
            }

            try
            {
                await _UserRepository.SetFirstTimeToFalseAsync(User.Id);
            }
            catch (Exception ex)
            {
                new ChangePasswordResponse { IsSuccessful = false, Errors = [ex.Message] };
            }

            return new ChangePasswordResponse { IsSuccessful = true, Errors = [] };
        }

        public async Task<ApproveUserResponse> ApproveUserAsync(ApproveUserRequest request, string AdminID)
        {
            try
            {
                await _UserRepository.ApproveUserAsync(request.UserID, AdminID);
            }
            catch (Exception ex)
            {
                return new ApproveUserResponse { IsSuccessful = false, Error = ex.Message };
            }

            var user = _UserManger.Users.FirstOrDefault(u => u.Id == request.UserID);
            var UniqueUserCode = await _UserManger.GenerateEmailConfirmationTokenAsync(user);
            //Encode User Code to send in URL (raw usercode will mess with url parameters)
            var EncodedUniqueUserCode = HttpUtility.UrlEncode(UniqueUserCode);
            //Generate email confirmation URL
            var BaseUrl = _Configuration["BaseUrl"];
            var URL =
                $"https://{BaseUrl}/api/Accounts/ConfirmEmail?UserID={user.Id}&UniqueUserCode={EncodedUniqueUserCode}";
            //Send Email
            try
            {
                // await _Email.SendEmail(user.Email, "Central Kitchen - Email Confirmation", URL);
                await _Email.SendConfirmationEmail(user.Email, "Central Kitchen - Email Confirmation", URL, user.UserName);
            }
            catch (Exception)
            {
                // return new ApproveUserResponse { IsSuccessful = false, Errors = ["An Error occurred while sending Email Confirmation"] };
                return new ApproveUserResponse { IsSuccessful = false };
            }


            return new ApproveUserResponse { IsSuccessful = true };
        }

        public async Task<FreezeUserResponse> FreezeUserAsync(FreezeUserRequest Request, string AdminID)
        {
            try
            {
                await _UserRepository.FreezeUser(Request.UserID, AdminID);
            }
            catch (Exception ex)
            {
                return new FreezeUserResponse { IsSuccessful = false, Error = ex.Message };
            }

            return new FreezeUserResponse { IsSuccessful = true };
        }

        public async Task<UnfreezeUserResponse> UnfreezeUserAsync(UnfreezeUserRequest Request)
        {
            try
            {
                await _UserRepository.UnfreezeUser(Request.UserID);
            }
            catch (Exception ex)
            {
                return new UnfreezeUserResponse { IsSuccessful = false, Error = ex.Message };
            }

            return new UnfreezeUserResponse { IsSuccessful = true };
        }

        public async Task<AllUsersResponse> GetAllUsersAsync()
        {
            var Users = await _UserManger.GetUsersInRoleAsync("User");
            return new AllUsersResponse { Users = Users.ToList() };
        }

        public UserDetailReponse GetUserDetail(string UserID)
        {
            UserDetail UserDetail;

            try
            {
                UserDetail = _UserDetailRepository.GetUserDetailEntry(UserID);
            }
            catch (Exception ex)
            {
                return new UserDetailReponse { IsSuccessful = false, Error = ex.Message };
            }

            return new UserDetailReponse
            {
                IsSuccessful = true,
                BusinessName = UserDetail.BusinessName,
                TypeOfBusiness = UserDetail.TypeOfBusiness,
                SubTypeOfBusiness = UserDetail.SubTypeOfBusiness,
                PreferredLocation = UserDetail.PreferredLocation,
                ContactName = UserDetail.ContactName,
                ContactTitle = UserDetail.ContactTitle,
                TypeOfProperty = UserDetail.TypeOfProperty,
                Street = UserDetail.Street,
                City = UserDetail.City,
                State = UserDetail.State,
                ZipCode = UserDetail.ZipCode,
                MobileNumber = UserDetail.MobileNumber,
                BusinessPhoneNumber = UserDetail.BusinessPhoneNumber,
                BusinessFaxNumber = UserDetail.BusinessFaxNumber,
                Website = UserDetail.Website,
                Comments = UserDetail.Comments
            };
        }
    }
}