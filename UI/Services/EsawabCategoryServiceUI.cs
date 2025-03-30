namespace UI.Services;

public class EsawabCategoryServiceUI : BaseServiceUI<EsawabCategory>, IEsawabCategoryRepoUI
{
    private readonly HttpClient _httpClient;
    private AppUsers _UserSession = new AppUsers();

    public EsawabCategoryServiceUI(HttpClient httpClient, AppUsers userSession)
        : base(httpClient, userSession)
    {
        _httpClient = httpClient;
        _UserSession = userSession;
    }

}