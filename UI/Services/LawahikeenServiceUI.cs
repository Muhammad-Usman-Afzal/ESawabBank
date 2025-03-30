namespace UI.Services;

public class LawahikeenServiceUI : BaseServiceUI<Lawahikeen>, ILawahikeenRepoUI
{
    private readonly HttpClient _httpClient;
    private AppUsers _UserSession = new AppUsers();

    public LawahikeenServiceUI(HttpClient httpClient, AppUsers userSession)
        : base(httpClient, userSession)
    {
        _httpClient = httpClient;
        _UserSession = userSession;
    }
}