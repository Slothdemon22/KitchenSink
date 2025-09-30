using CentralKitchen.Shared.Models.Accounts;

namespace CentralKitchen.API.Services
{
    public interface IAccountService
    {
        Task<AccountRegisterationResponse> RegisterAsync(AccountRegisterationRequest Request);
        Task<EmailConfirmationResponse> ConfirmEmailAsync(string UserID, string UniqueUserCode);
        Task<LoginResponse> LoginAsync(LoginRequest Request);
        Task<ChangePasswordResponse> ChangePasswordAsync(ChangePasswordRequest Request);
        Task<ApproveUserResponse> ApproveUserAsync(ApproveUserRequest Request, string AdminID);
        Task<FreezeUserResponse> FreezeUserAsync(FreezeUserRequest Request, string AdminID);
        Task<UnfreezeUserResponse> UnfreezeUserAsync(UnfreezeUserRequest Request);
        Task<AllUsersResponse> GetAllUsersAsync();
        UserDetailReponse GetUserDetail(string UserID);
    }
}
