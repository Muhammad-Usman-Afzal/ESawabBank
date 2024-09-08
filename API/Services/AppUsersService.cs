using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Services;

public class AppUsersService : BaseService<AppUsers>, IAppUsersRepo
{
    private readonly IBaseRepository<AppUsers> _baseRepo;

    public AppUsersService(ESawabContext context, IBaseRepository<AppUsers> baseRepo)
        : base(context)
    {
        _baseRepo = baseRepo;
    }

    public string GenerateToken(AppUsers oUser)
    {
        try
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, oUser.FirstName),
                new Claim(ClaimTypes.NameIdentifier, oUser.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Nbf, new DateTimeOffset(DateTime.Now).ToUnixTimeSeconds().ToString()),
                new Claim(JwtRegisteredClaimNames.Exp, new DateTimeOffset(DateTime.Now.AddMinutes(1)).ToUnixTimeSeconds().ToString())
            };

            ////Role Admin, User
            //if (user.flgSuper)
            //{
            //    claims.Add(new Claim(ClaimTypes.Role, "Admin"));
            //}
            //else
            //{
            //    claims.Add(new Claim(ClaimTypes.Role, "User"));
            //}

            var Token = new JwtSecurityToken(
                new JwtHeader(
                    new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes("PTSkiSecretKeyJWTkliyaBahutSecret")), SecurityAlgorithms.HmacSha256)),
                new JwtPayload(claims)
                );

            string TokenString = "";
            TokenString = new JwtSecurityTokenHandler().WriteToken(Token);
            return TokenString;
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

}
