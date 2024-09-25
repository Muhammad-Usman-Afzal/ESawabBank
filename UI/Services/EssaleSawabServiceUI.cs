namespace UI.Services;

public class EssaleSawabServiceUI : BaseServiceUI<EssaleSawab>, IEssaleSawabRepoUI
{
    private readonly HttpClient _httpClient;

    public EssaleSawabServiceUI(HttpClient httpClient)
        : base(httpClient)
    {
        _httpClient = httpClient;
    }

}