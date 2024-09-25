using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Services
{
    public class SawabRequetService : BaseService<SawabRequest>, ISawabRequestRepository
    {
        private readonly IBaseRepository<SawabRequest> _ibaseRepository;

        public SawabRequetService(ESawabContext cmsContext, IBaseRepository<SawabRequest> ibaseRepository)
            : base(cmsContext)
        {
            _ibaseRepository = ibaseRepository;
        }
    }
}