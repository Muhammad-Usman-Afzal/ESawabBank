using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Services;

public class AppUsersService : BaseService<AppUsers>, IAppUsersRepo
{
    private readonly IBaseRepository<AppUsers> _baseRepo;
    private IConfiguration _configuration;

    public AppUsersService(ESawabContext context, IBaseRepository<AppUsers> baseRepo, IConfiguration configuration)
        : base(context)
    {
        _baseRepo = baseRepo;
        _configuration = configuration;
    }

    private string GenerateToken(AppUsers oUser)
    {
        try
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]);

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                new Claim(ClaimTypes.Name, oUser.FirstName),
                new Claim(ClaimTypes.Role, "Admin")
            }),
                Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpiryMinutes"])),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(secretKey), SecurityAlgorithms.HmacSha256)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return "";
        }
    }

    //public async Task<AppUsers> ValidateLogin(AppUsers appUsers)
    //{
    //    try
    //    {
    //        AppUsers User = new AppUsers();
    //       // UserDetails IsAnyUserAlreadyLoggedIn = new UserDetails();

    //        User = await _baseRepo.GetSingleByCondition(o => EF.Functions.Collate(o.UserCode, "SQL_Latin1_General_CP1_CS_AS") == appUsers.UserCode && EF.Functions.Collate(o.Password, "SQL_Latin1_General_CP1_CS_AS") == appUsers.Password && o.IsActive == true) ?? new AppUsers();

    //        if (User != null)
    //        {
    //            User.BearerToken = GenerateToken(User);
    //            return User;
    //        }
    //        else
    //        {
    //            return new AppUsers();
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        APILogger.WriteLog(ex);
    //        return new AppUsers();
    //    }
    //}

    //public bool IsUserDuplicate(string UserName)
    //{
    //    try
    //    {
    //        return _baseRepo.GetBooleanByCondition(o => o.UserName == UserName);
    //    }
    //    catch (Exception ex)
    //    {
    //        APILogger.WriteLog(ex);
    //        return false;
    //    }
    //}

    public async Task<List<AppUsers>> GetAllActiveUsers()
    {
        try
        {
            return await _baseRepo.GetByCondition(o => o.IsActive == true && o.IsDeleted == false).ToListAsync() ?? new List<AppUsers>();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return null;
        }
    }

    public async Task<AppUsers> ValidateLogin(AppUsers AppUsers)
    {
        try
        {
            AppUsers User = new AppUsers();

            User = await _baseRepo.GetSingleByCondition(o => o.Contact == AppUsers.Contact && EF.Functions.Collate(o.Password, "SQL_Latin1_General_CP1_CS_AS") == AppUsers.Password) ?? new AppUsers();

            if (User != null && User.Id > 0)
            {
                User.BearerToken = GenerateToken(User);
                return User;
            }
            else
            {
                return new AppUsers();
            }
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new AppUsers();
        }
    }

}
