namespace API.Repositories;

public interface IAppUsersRepo : IBaseRepository<AppUsers>
{
    Task<List<AppUsers>> GetAllActiveUsers();
    Task<AppUsers> ValidateLogin(AppUsers AppUsers);
}
