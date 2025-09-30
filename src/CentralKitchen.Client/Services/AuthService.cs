using System.Net.Http.Json;
using Blazored.LocalStorage;
using CentralKitchen.Shared.Models.Accounts;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MudBlazor;

namespace CentralKitchen.Client.Services;

public class AuthService : IAuthService
{
 private readonly HttpClient _http;
    private readonly ISnackbar _snackbar;
    private readonly NavigationManager _navigationManager;
    private readonly ILocalStorageService _localStorage;
    private readonly AuthenticationStateProvider _authStateProvider;


    public AuthService(HttpClient httpClient, ISnackbar snackbar,
        NavigationManager navigationManager, ILocalStorageService localStorage, AuthenticationStateProvider authStateProvider)
    {
        _http = httpClient;
        _snackbar = snackbar;
        _navigationManager = navigationManager;
        _localStorage = localStorage;
        _authStateProvider = authStateProvider;
    }

    public async Task Register(AccountRegisterationRequest request)
    {
        
        
        
        
        var result = await _http.PostAsJsonAsync("api/accounts/UserRegistration", request);
        if (result != null)
        {
            var response = await result.Content.ReadFromJsonAsync<AccountRegisterationResponse>();

            if (!response.IsSuccessful && response.Errors != null)
            {
                foreach (var error in response.Errors)
                {
                    // _toastService.ShowError(error);
                    _snackbar.Add(error, Severity.Error);
                }
            }
            else if (!response.IsSuccessful)
            {
                // _toastService.ShowError("An Unexpected error occured");
                _snackbar.Add($"An Unexpected error occured.", Severity.Error);
            }
            else
            {
                // _toastService.ShowSuccess("Registration successful! You may login now. :)");
                _snackbar.Add($"You are now registered.", Severity.Success);
                _navigationManager.NavigateTo("/RegisterSuccess");

            }
        }
    }

    public async Task Login(LoginRequest request)
    {
        var result = await _http.PostAsJsonAsync("api/login", request);
        if (result != null)
        {
            var response = await result.Content.ReadFromJsonAsync<LoginResponse>();

            if (!response.IsSuccessful && response.Error != null)
            {
                _snackbar.Add(response.Error, Severity.Error);
            }
            else if (!response.IsSuccessful)
            {
                _snackbar.Add($"An Unexpected error occured.", Severity.Error);
            }
            else
            {
                if (response.Token != null)
                {
                    await _localStorage.SetItemAsStringAsync("authToken", response.Token);
                    await _authStateProvider.GetAuthenticationStateAsync();
                }

                // _snackbar.Add($"You are now logged in.", Severity.Success);
                _navigationManager.NavigateTo("/scheduler");
            }
        }
    }

    public async Task Logout()
    {
        await _localStorage.RemoveItemAsync("authToken");
        await _authStateProvider.GetAuthenticationStateAsync();
        _navigationManager.NavigateTo("/login");
    }
}