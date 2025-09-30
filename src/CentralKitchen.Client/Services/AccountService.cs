using System.Net.Http.Json;
using CentralKitchen.Shared.Entity;
using CentralKitchen.Shared.Models.Accounts;

namespace CentralKitchen.Client.Services;

public class AccountService : IAccountService
{
    private readonly HttpClient _http;

    public AccountService(HttpClient http)
    {
        _http = http;
    }

    public event Action? OnChange;
    public List<User> Users { get; set; }
    public UserDetailReponse UserDetails { get; set; }

    public async Task GetUsers()
    {
        try
        {
            var result = await _http.GetFromJsonAsync<AllUsersResponse>("api/Accounts/GetAllUser");

            if (result != null)
            {
                Users = result.Users;
            }

            OnChange?.Invoke();
        }
        catch (Exception e)
        {
            throw e;
        }
    }

    public async Task FreezeUser(string userId)
    {
        try
        {
            FreezeUserRequest freezeUserRequest = new FreezeUserRequest { UserID = userId };
            await _http.PutAsJsonAsync("api/Accounts/FreezeUser", freezeUserRequest);


            OnChange?.Invoke();
        }
        catch (Exception e)
        {
            throw e;
        }
    }

    public async Task UnFreezeUser(string userId)
    {
        try
        {
            UnfreezeUserRequest unFreezeUserRequest = new UnfreezeUserRequest { UserID = userId };
            await _http.PutAsJsonAsync("api/Accounts/UnFreezeUser", unFreezeUserRequest);

            OnChange?.Invoke();
        }
        catch (Exception e)
        {
            throw e;
        }
    }
    
    public async Task ApproveUser(string userId)
    {
        try
        {
            ApproveUserRequest approveUserRequest = new ApproveUserRequest { UserID = userId };
            await _http.PutAsJsonAsync("api/Accounts/ApproveUser", approveUserRequest);

            OnChange?.Invoke();
        }
        catch (Exception e)
        {
            throw e;
        }
    }

    public async Task GetUserDetails(string userId)
    {
        try
        {
            var result = await _http.GetFromJsonAsync<UserDetailReponse>($"api/Accounts/GetUserDetail/{userId}");

            if (result != null)
            {
                UserDetails = result;
            }

            OnChange?.Invoke();
        }
        catch (Exception e)
        {
            throw e;
        }        
    }
}