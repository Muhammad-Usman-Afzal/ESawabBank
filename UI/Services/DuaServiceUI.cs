namespace UI.Services;

public class DuaServiceUI : BaseServiceUI<Dua>, IDuaRepoUI
{
    private readonly HttpClient _httpClient;
    private AppUsers _UserSession = new AppUsers();

    public DuaServiceUI(HttpClient httpClient, AppUsers userSession)
        : base(httpClient,userSession)
    {
        _httpClient = httpClient;
        _UserSession = userSession;
    }
}