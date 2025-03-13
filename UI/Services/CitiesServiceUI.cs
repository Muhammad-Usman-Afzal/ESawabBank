namespace UI.Services;

public class CitiesServiceUI : BaseServiceUI<Cities>, ICitiesRepoUI
{
    private readonly HttpClient _httpClient;

    public CitiesServiceUI(HttpClient httpClient)
        : base(httpClient)
    {
        _httpClient = httpClient;
    }

}