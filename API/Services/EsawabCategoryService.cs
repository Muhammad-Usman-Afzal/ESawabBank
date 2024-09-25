using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Services
{
    public class EsawabCategoryService : BaseService<EsawabCategory>, IEsawabCategoryRepository
    {
        private readonly IBaseRepository<EsawabCategory> _ibaseRepository;

        public EsawabCategoryService(ESawabContext cmsContext, IBaseRepository<EsawabCategory> ibaseRepository)
            : base(cmsContext)
        {
            _ibaseRepository = ibaseRepository;
        }
    }
}