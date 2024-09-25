namespace UI.Services;

public class DuaServiceUI : BaseServiceUI<Dua>, IDuaRepoUI
{
    private readonly HttpClient _httpClient;

    public DuaServiceUI(HttpClient httpClient)
        : base(httpClient)
    {
        _httpClient = httpClient;
    }
}