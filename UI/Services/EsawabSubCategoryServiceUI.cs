namespace UI.Services;

public class EsawabSubCategoryServiceUI : BaseServiceUI<EsawabSubCategory>, IEsawabSubCategoryRepoUI
{
    private readonly HttpClient _httpClient;

    public EsawabSubCategoryServiceUI(HttpClient httpClient)
        : base(httpClient)
    {
        _httpClient = httpClient;
    }

}