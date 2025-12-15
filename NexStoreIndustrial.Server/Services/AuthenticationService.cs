using Microsoft.AspNetCore.Components;using Microsoft.JSInterop;
using NexStoreIndustrial.Core.Models;
using NexStoreIndustrial.Core.Services;

namespace NexStoreIndustrial.Server.Services
{
    public class AuthenticationService
    {
        private readonly IUserService _userService;
        private readonly IJSRuntime _jsRuntime;
        private readonly NavigationManager _navigationManager;

        public event Action<User>? OnUserLoggedIn;
        public event Action? OnUserLoggedOut;

        public AuthenticationService(
            IUserService userService,
            IJSRuntime jsRuntime,
            NavigationManager navigationManager)
        {
            _userService = userService;
            _jsRuntime = jsRuntime;
            _navigationManager = navigationManager;
        }

        public async Task<User?> GetCurrentUserAsync()
        {
            try
            {
                // ?????›¥?????????
                var userJson = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", "currentUser");
                if (!string.IsNullOrEmpty(userJson))
                {
                    return System.Text.Json.JsonSerializer.Deserialize<User>(userJson);
                }
                return null;
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("JavaScript interop calls cannot be issued at this time"))
            {
                // ????????????? JavaScript ??????????
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting current user: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> LoginAsync(string username, string password, bool rememberMe)
        {
            try
            {
                var user = await _userService.LoginAsync(username, password);
                if (user != null)
                {
                    // ????????"?????"?????????????›¥??????›¥??????????
                    var userJson = System.Text.Json.JsonSerializer.Serialize(user);
                    
                    try
                    {
                        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "currentUser", userJson);
                    }
                    catch (InvalidOperationException ex) when (ex.Message.Contains("JavaScript interop calls cannot be issued at this time"))
                    {
                        // ????????????? JavaScript ??????????
                        // ??????????????????????›¥??????›¥
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error storing user to local storage: {ex.Message}");
                    }
                    
                    OnUserLoggedIn?.Invoke(user);
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task LogoutAsync()
        {
            try
            {
                // ?????????????????????????????????????
                await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "currentUser");
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("JavaScript interop calls cannot be issued at this time"))
            {
                // ????????????? JavaScript ??????????
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error clearing user from local storage: {ex.Message}");
            }
            finally
            {
                OnUserLoggedOut?.Invoke();
                _navigationManager.NavigateTo("/");
            }
        }

        public async Task<bool> IsUserLoggedInAsync()
        {
            var user = await GetCurrentUserAsync();
            return user != null;
        }
    }
}