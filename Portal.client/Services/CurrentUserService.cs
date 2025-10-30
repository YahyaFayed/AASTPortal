using System.Net.Http.Json;

public class CurrentUserService
{
    private readonly HttpClient _http;

    public UserSession? CurrentUser { get; private set; }

    public CurrentUserService(HttpClient http)
    {
        _http = http;
    }

    
    public async Task<bool> LoadSessionAsync(string token)
    {
        try
        {
            CurrentUser = await _http.GetFromJsonAsync<UserSession>($"api/auth/validate/{token}");
            return CurrentUser != null;
        }
        catch
        {
            CurrentUser = null;
            return false;
        }
    }

    public bool IsLoggedIn => CurrentUser != null;
}

public class UserSession
{
    public string? UserId { get; set; }
    public string? Role { get; set; }
}
