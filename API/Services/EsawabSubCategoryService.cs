using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Services
{
    public class EsawabSubCategoryService : BaseService<EsawabSubCategory>, IEsawabSubCategoryRepository
    {
        private readonly IBaseRepository<EsawabSubCategory> _ibaseRepository;

        public EsawabSubCategoryService(ESawabContext cmsContext, IBaseRepository<EsawabSubCategory> ibaseRepository)
            : base(cmsContext)
        {
            _ibaseRepository = ibaseRepository;
        }
    }
}