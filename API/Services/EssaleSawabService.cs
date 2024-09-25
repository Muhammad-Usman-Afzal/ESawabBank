using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Services
{
    public class EssaleSawabService : BaseService<EssaleSawab>, IEssaleSawabRepository
    {
        private readonly IBaseRepository<EssaleSawab> _ibaseRepository;

        public EssaleSawabService(ESawabContext cmsContext, IBaseRepository<EssaleSawab> ibaseRepository)
            : base(cmsContext)
        {
            _ibaseRepository = ibaseRepository;
        }
    }
}