namespace UI.Services;

public class SawabRequestServiceUI : BaseServiceUI<SawabRequest>, ISawabRequestRepoUI
{
    private readonly HttpClient _httpClient;
    private AppUsers _UserSession = new AppUsers();

    public SawabRequestServiceUI(HttpClient httpClient, AppUsers userSession)
        : base(httpClient, userSession)
    {
        _httpClient = httpClient;
        _UserSession = userSession;
    }

}