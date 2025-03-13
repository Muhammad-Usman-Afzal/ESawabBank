using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Services;

public class CountriesService : BaseService<Countries>, ICountriesRepo
{
    private readonly IBaseRepository<Countries> _baseRepo;

    public CountriesService(ESawabContext context, IBaseRepository<Countries> baseRepo)
        : base(context)
    {
        _baseRepo = baseRepo;
    }
}
