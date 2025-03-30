namespace UI.Services;

public class AppUsersServiceUI : BaseServiceUI<AppUsers>, IAppUsersRepoUI
{
    private readonly HttpClient _httpClient;
    private readonly AuthenticationStateProvider oAuth;
    private AppUsers _UserSession=new AppUsers();

    public AppUsersServiceUI(HttpClient httpClient,AuthenticationStateProvider authenticationState, AppUsers userSession)
        : base(httpClient,userSession)
    {
        _httpClient = httpClient;
        oAuth = authenticationState;
        _UserSession = userSession;
    }

    public async Task<AppUsers> ValidateLogin(AppUsers oModel)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("AppUsers/ValidateLogin", oModel);
            var result = await response.Content.ReadFromJsonAsync<AppUsers>();

            if (!string.IsNullOrEmpty(result.BearerToken))
            {
                Preferences.Set("User", JsonSerializer.Serialize(result));
                ((AuthStateProvider)oAuth).NotifyUserAuthentication(result.BearerToken);
                return result;
            }
            return result;
        }
        catch (Exception ex)
        {
            UILogger.WriteLog(ex);
            return new AppUsers();
        }
    }

}