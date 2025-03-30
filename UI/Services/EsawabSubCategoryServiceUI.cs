namespace UI.Services;

public class EsawabSubCategoryServiceUI : BaseServiceUI<EsawabSubCategory>, IEsawabSubCategoryRepoUI
{
    private readonly HttpClient _httpClient;
    private AppUsers _UserSession = new AppUsers();

    public EsawabSubCategoryServiceUI(HttpClient httpClient, AppUsers userSession)
        : base(httpClient, userSession)
    {
        _httpClient = httpClient;
        _UserSession = userSession;
    }

}