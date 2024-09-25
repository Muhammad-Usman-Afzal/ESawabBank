namespace UI.Services;

public class LawahikeenServiceUI : BaseServiceUI<Lawahikeen>, ILawahikeenRepoUI
{
    private readonly HttpClient _httpClient;

    public LawahikeenServiceUI(HttpClient httpClient)
        : base(httpClient)
    {
        _httpClient = httpClient;
    }
}