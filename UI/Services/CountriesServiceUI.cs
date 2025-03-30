namespace UI.Services;

public class CountriesServiceUI : BaseServiceUI<Countries>, ICountriesRepoUI
{
    private readonly HttpClient _httpClient;
    private AppUsers _UserSession = new AppUsers();

    public CountriesServiceUI(HttpClient httpClient, AppUsers userSession)
        : base(httpClient, userSession)
    {
        _httpClient = httpClient;
        _UserSession = userSession;
    }

}