namespace UI.Services;

public class SawabRequestServiceUI : BaseServiceUI<SawabRequest>, ISawabRequestRepoUI
{
    private readonly HttpClient _httpClient;

    public SawabRequestServiceUI(HttpClient httpClient)
        : base(httpClient)
    {
        _httpClient = httpClient;
    }

}