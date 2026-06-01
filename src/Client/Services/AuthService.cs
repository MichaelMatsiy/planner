using Planner.Shared.DTOs;
using System.Net.Http.Json;

namespace Planner.Client.Services;

public class AuthService(HttpClient http)
{
    public UserDto? CurrentUser { get; private set; }
    public bool IsAuthenticated => CurrentUser is not null;

    public event Action? OnChange;

    public async Task InitializeAsync()
    {
        try
        {
            CurrentUser = await http.GetFromJsonAsync<UserDto>("/auth/me");
        }
        catch
        {
            CurrentUser = null;
        }
        OnChange?.Invoke();
    }

    public void Login() => http.GetAsync("/auth/login");

    public async Task LogoutAsync()
    {
        await http.GetAsync("/auth/logout");
        CurrentUser = null;
        OnChange?.Invoke();
    }
}
