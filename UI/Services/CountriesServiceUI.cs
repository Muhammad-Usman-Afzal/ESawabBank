namespace UI.Services;

public class CountriesServiceUI : BaseServiceUI<Countries>, ICountriesRepoUI
{
    private readonly HttpClient _httpClient;

    public CountriesServiceUI(HttpClient httpClient)
        : base(httpClient)
    {
        _httpClient = httpClient;
    }

}