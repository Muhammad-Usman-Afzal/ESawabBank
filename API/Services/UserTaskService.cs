using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Services
{
    public class UserTaskService : BaseService<UserTask>, IUserTaskRepository
    {
        private readonly IBaseRepository<UserTask> _ibaseRepository;

        public UserTaskService(ESawabContext cmsContext, IBaseRepository<UserTask> ibaseRepository)
            : base(cmsContext)
        {
            _ibaseRepository = ibaseRepository;
        }
    }
}