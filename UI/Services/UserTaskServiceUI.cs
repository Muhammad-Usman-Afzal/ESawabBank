namespace UI.Services;

public class UserTaskServiceUI : BaseServiceUI<UserTask>, IUserTaskRepoUI
{
    private readonly HttpClient _httpClient;
    private AppUsers _UserSession = new AppUsers();

    public UserTaskServiceUI(HttpClient httpClient, AppUsers userSession)
        : base(httpClient, userSession)
    {
        _httpClient = httpClient;
        _UserSession = userSession;
    }

}