using Microsoft.AspNetCore.Authorization;

namespace API.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class AppUsersController : ControllerBase
{
    private readonly IAppUsersRepo _AppUsersRepo;

    public AppUsersController(IAppUsersRepo AppUsersRepo)
    {
        _AppUsersRepo = AppUsersRepo;
    }

    [Route("GetAllUsers")]
    [HttpGet]
    public async Task<ActionResult<List<AppUsers>>> GetAllUsers()
    {
        try
        {
            return await _AppUsersRepo.GetAll().ToListAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new List<AppUsers>();
        }
    }

    [HttpGet("GetAppUsersById")]
    public async Task<ActionResult<AppUsers>> GetAppUsersById(int id)
    {
        try
        {
            return await _AppUsersRepo.GetById(id) ?? new AppUsers();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new AppUsers();
        }
    }

    [AllowAnonymous]
    [HttpPost("Create")]
    public async Task<ActionResult<AppUsers>> Create(AppUsers appUsers)
    {
        try
        {
            if (appUsers == null)
            {
                return Problem("Entity set 'PTSContext.AppUsers'  is null.");
            }

            await _AppUsersRepo.Create(appUsers);

            return CreatedAtAction("GetAppUsersById", new { id = appUsers.Id }, appUsers);
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new AppUsers();
        }
    }

    [HttpPost("Update")]
    public async Task<ActionResult<AppUsers>> Update(AppUsers appUsers)
    {
        try
        {
            if (appUsers == null)
            {
                return Problem("Entity set 'PTSContext.AppUsers'  is null.");
            }

            await _AppUsersRepo.Update(appUsers);

            return CreatedAtAction("GetAppUsersById", new { id = appUsers.Id }, appUsers);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new AppUsers(); }
    }

    //[HttpGet("IsUserDuplicate")]
    //public ActionResult<bool> IsUserDuplicate(string UserCode)
    //{
    //    try
    //    {
    //        return _AppUsersRepo.IsUserDuplicate(UserCode);
    //    }
    //    catch (Exception ex) { APILogger.WriteLog(ex); return false; }
    //}

    [HttpGet("GetAllActiveUsers")]
    public async Task<ActionResult<List<AppUsers>>> GetAllActiveUsers()
    {
        try
        {
            return await _AppUsersRepo.GetAllActiveUsers() ?? new List<AppUsers>();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new List<AppUsers>();
        }
    }
    
    [HttpGet("IsUserAlreadyExists")]
    public ActionResult<bool> IsUserAlreadyExists(string UserProvidedContact)
    {
        try
        {
            return _AppUsersRepo.GetBooleanByCondition(x => x.Contact == UserProvidedContact);
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return false;
        }
    }

    //[HttpPost("ValidateLogin")]
    //public async Task<ActionResult<AppUsers>> ValidateLogin(AppUsers UserDetails)
    //{
    //    try
    //    {
    //        if (UserDetails == null || string.IsNullOrEmpty(UserDetails.UserName) || string.IsNullOrEmpty(UserDetails.Password))
    //            return Problem("Please provide Usercode & Password both");

    //        return await _AppUsersRepo.ValidateLogin(UserDetails);
    //    }
    //    catch (Exception ex) { APILogger.WriteLog(ex); return new AppUsers(); }
    //}

    // PUT: api/AppUsers/5
    //[HttpPut("{id}")]
    //public async Task<IActionResult> PutAppUsers(int id, AppUsers AppUsers)
    //{
    //    if (id != AppUsers.Id)
    //    {
    //        return BadRequest();
    //    }

    //    _context.Entry(AppUsers).State = EntityState.Modified;

    //    try
    //    {
    //        await _context.SaveChangesAsync();
    //    }
    //    catch (DbUpdateConcurrencyException)
    //    {
    //        if (!AppUsersExists(id))
    //        {
    //            return NotFound();
    //        }
    //        else
    //        {
    //            throw;
    //        }
    //    }

    //    return NoContent();
    //}

    // DELETE: api/AppUsers/5
    //[HttpDelete("{id}")]
    //public async Task<IActionResult> DeleteAppUsers(int id)
    //{
    //    if (_context.AppUsers == null)
    //    {
    //        return NotFound();
    //    }
    //    var AppUsers = await _context.AppUsers.FindAsync(id);
    //    if (AppUsers == null)
    //    {
    //        return NotFound();
    //    }

    //    _context.AppUsers.Remove(AppUsers);
    //    await _context.SaveChangesAsync();

    //    return NoContent();
    //}

    //private bool AppUsersExists(int id)
    //{
    //    return (_context.AppUsers?.Any(e => e.Id == id)).GetValueOrDefault();
    //}

    [AllowAnonymous]
    [HttpPost("ValidateLogin")]
    public async Task<ActionResult<AppUsers>> ValidateLogin(AppUsers oUser)
    {
        try
        {
            if (oUser == null || string.IsNullOrEmpty(oUser.Contact) || string.IsNullOrEmpty(oUser.Password))
                return Problem("Please provide Usercode & Password both");

            return await _AppUsersRepo.ValidateLogin(oUser);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new AppUsers(); }
    }

}
