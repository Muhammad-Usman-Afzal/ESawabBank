namespace UI.Services;

public class EsawabCategoryServiceUI : BaseServiceUI<EsawabCategory>, IEsawabCategoryRepoUI
{
    private readonly HttpClient _httpClient;

    public EsawabCategoryServiceUI(HttpClient httpClient)
        : base(httpClient)
    {
        _httpClient = httpClient;
    }

}