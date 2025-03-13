using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Services;

public class CitiesService : BaseService<Cities>, ICitiesRepo
{
    private readonly IBaseRepository<Cities> _baseRepo;

    public CitiesService(ESawabContext context, IBaseRepository<Cities> baseRepo)
        : base(context)
    {
        _baseRepo = baseRepo;
    }
}
