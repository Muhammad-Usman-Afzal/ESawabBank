using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Services
{
    public class EsawabDetailservice : BaseService<EsawabDetails>, IEsawabDetailsRepository
    {
        private readonly IBaseRepository<EsawabDetails> _ibaseRepository;

        public EsawabDetailservice(ESawabContext cmsContext, IBaseRepository<EsawabDetails> ibaseRepository)
            : base(cmsContext)
        {
            _ibaseRepository = ibaseRepository;
        }
    }
}