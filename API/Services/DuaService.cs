using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Services
{
    public class Duaervice : BaseService<Dua>, IDuaRepository
    {
        private readonly IBaseRepository<Dua> _ibaseRepository;

        public Duaervice(ESawabContext cmsContext, IBaseRepository<Dua> ibaseRepository)
            : base(cmsContext)
        {
            _ibaseRepository = ibaseRepository;
        }
    }
}