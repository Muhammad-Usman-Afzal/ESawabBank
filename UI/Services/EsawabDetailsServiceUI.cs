namespace UI.Services;

public class EsawabDetailsServiceUI : BaseServiceUI<EsawabDetails>, IEsawabDetailsRepoUI
{
    private readonly HttpClient _httpClient;

    public EsawabDetailsServiceUI(HttpClient httpClient)
        : base(httpClient)
    {
        _httpClient = httpClient;
    }

    
}