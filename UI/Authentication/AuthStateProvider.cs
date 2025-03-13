namespace UI.Authentication;

public class AuthStateProvider : AuthenticationStateProvider
{
    private readonly HttpClient oClient;
    private readonly AuthenticationState oAnonymus;

    public AuthStateProvider(HttpClient restClient)
    {
        oClient = restClient;
        oAnonymus = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            // User JSON retrieve karo
            string userJson = Preferences.Get("User", string.Empty);
            if (string.IsNullOrEmpty(userJson))
            {
                return oAnonymus;
            }

            // JSON ko AppUsers object mein deserialize karo
            AppUsers user = JsonSerializer.Deserialize<AppUsers>(userJson);
            if (user is not null)
            {
                string jwtTokenString = user.BearerToken;
                if (string.IsNullOrEmpty(jwtTokenString))
                {
                    return oAnonymus;
                }
                //UILog.oUser = user;
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(JwtParser.ParseClaimsFromJwt(jwtTokenString), "Bearer")));
            }
            else
            {
                return oAnonymus;
            }
        }
        catch (Exception ex)
        {
            UILogger.WriteLog(ex);
            return oAnonymus;
        }
    }

    public void NotifyUserAuthentication(string token)
    {
        try
        {
            var authenticatedUser = new ClaimsPrincipal(new ClaimsIdentity(JwtParser.ParseClaimsFromJwt(token), "jwtAuthType"));
            var authState = Task.FromResult(new AuthenticationState(authenticatedUser));
            NotifyAuthenticationStateChanged(authState);
        }
        catch (Exception ex)
        {
            UILogger.WriteLog(ex);
        }
    }

    public void NotifyUserLogout()
    {
        try
        {
            var authState = Task.FromResult(oAnonymus);
            NotifyAuthenticationStateChanged(authState);
        }
        catch (Exception ex)
        {
            UILogger.WriteLog(ex);
        }
    }
}