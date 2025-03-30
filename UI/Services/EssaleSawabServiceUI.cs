namespace UI.Services;

public class EssaleSawabServiceUI : BaseServiceUI<EssaleSawab>, IEssaleSawabRepoUI
{
    private readonly HttpClient _httpClient;
    private AppUsers _UserSession = new AppUsers();

    public EssaleSawabServiceUI(HttpClient httpClient, AppUsers userSession)
        : base(httpClient, userSession)
    {
        _httpClient = httpClient;
        _UserSession = userSession;
    }

}