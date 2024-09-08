namespace API.Repositories;

public interface IAppUsersRepo : IBaseRepository<AppUsers>
{
    //bool IsUserDuplicate(string UserName);
    Task<List<AppUsers>> GetAllActiveUsers();
    //Task<AppUsers> ValidateLogin(AppUsers appUsers);
}
