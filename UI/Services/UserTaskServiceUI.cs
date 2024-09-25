namespace UI.Services;

public class UserTaskServiceUI : BaseServiceUI<UserTask>, IUserTaskRepoUI
{
    private readonly HttpClient _httpClient;

    public UserTaskServiceUI(HttpClient httpClient)
        : base(httpClient)
    {
        _httpClient = httpClient;
    }

}