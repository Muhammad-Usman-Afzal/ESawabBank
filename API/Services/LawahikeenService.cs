using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Services
{
    public class Lawahikeenervice : BaseService<Lawahikeen>, ILawahikeenRepository
    {
        private readonly IBaseRepository<Lawahikeen> _ibaseRepository;

        public Lawahikeenervice(ESawabContext cmsContext, IBaseRepository<Lawahikeen> ibaseRepository)
            : base(cmsContext)
        {
            _ibaseRepository = ibaseRepository;
        }
    }
}