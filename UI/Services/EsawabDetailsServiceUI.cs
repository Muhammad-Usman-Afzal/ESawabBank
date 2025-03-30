namespace UI.Services;

public class EsawabDetailsServiceUI : BaseServiceUI<EsawabDetails>, IEsawabDetailsRepoUI
{
    private readonly HttpClient _httpClient;
    private AppUsers _UserSession = new AppUsers();

    public EsawabDetailsServiceUI(HttpClient httpClient, AppUsers userSession)
        : base(httpClient, userSession)
    {
        _httpClient = httpClient;
        _UserSession = userSession;
    }


}