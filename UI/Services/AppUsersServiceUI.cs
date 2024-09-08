namespace UI.Services;

public class AppUsersServiceUI : BaseServiceUI<AppUsers>, IAppUsersRepoUI
{
    private readonly HttpClient _httpClient;
    private readonly AuthenticationStateProvider oAuth;
    private readonly ILocalStorageService oStorageService;

    public AppUsersServiceUI(HttpClient httpClient,AuthenticationStateProvider authenticationState, ILocalStorageService localStorage)
        : base(httpClient)
    {
        _httpClient = httpClient;
        oAuth= authenticationState;
        oStorageService = localStorage;
    }

    public async Task<AppUsers> ValidateLogin(AppUsers oModel)
    {
        try
        {
            var result = await _httpClient.PostAsJsonAsync("AppUsers/ValidateLogin", oModel)
                .Result.Content.ReadFromJsonAsync<AppUsers>();

            //if (!string.IsNullOrEmpty(result.BearerToken))
            //{
            //    await oStorageService.SetItemAsync("User", result);
            //    ((AuthStateProvider)oAuth).NotifyUserAuthentication(result.BearerToken);
            //    return result;
            //}
            return result;
        }
        catch (Exception ex)
        {
            UILogger.WriteLog(ex);
            return new AppUsers();
        }
    }
}