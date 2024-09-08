using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Services
{
    public class SawabRequestervice : BaseService<SawabRequest>, ISawabRequestRepository
    {
        private readonly IBaseRepository<SawabRequest> _ibaseRepository;

        public SawabRequestervice(ESawabContext cmsContext, IBaseRepository<SawabRequest> ibaseRepository)
            : base(cmsContext)
        {
            _ibaseRepository = ibaseRepository;
        }
    }
}