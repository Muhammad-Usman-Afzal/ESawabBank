namespace API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CitiesController : ControllerBase
{
    private readonly ICitiesRepo _CitiesRepo;

    public CitiesController(ICitiesRepo CitiesRepo)
    {
        _CitiesRepo = CitiesRepo;
    }

    [Route("GetAllCities")]
    [HttpGet]
    public async Task<ActionResult<List<Cities>>> GetAllCities()
    {
        try
        {
            return await _CitiesRepo.GetAll().ToListAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new List<Cities>();
        }
    }

    [HttpGet("GetCitiesById")]
    public async Task<ActionResult<Cities>> GetCitiesById(int id)
    {
        try
        {
            return await _CitiesRepo.GetById(id) ?? new Cities();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new Cities();
        }
    }

    [HttpGet("GetCitiesByCountry")]
    public async Task<ActionResult<List<Cities>>> GetCitiesByCountry(int CountryId)
    {
        try
        {
            return await _CitiesRepo.GetByCondition(x => x.CountryId == CountryId).ToListAsync() ?? new List<Cities>();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new List<Cities>();
        }
    }


    [HttpPost("Create")]
    public async Task<ActionResult<Cities>> Create(Cities Cities)
    {
        try
        {
            if (Cities == null)
            {
                return Problem("Entity set 'PTSContext.Cities'  is null.");
            }

            await _CitiesRepo.Create(Cities);

            return CreatedAtAction("GetCitiesById", new { id = Cities.Id }, Cities);
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new Cities();
        }
    }

    [HttpPost("Update")]
    public async Task<ActionResult<Cities>> Update(Cities Cities)
    {
        try
        {
            if (Cities == null)
            {
                return Problem("Entity set 'PTSContext.Cities'  is null.");
            }

            await _CitiesRepo.Update(Cities);

            return CreatedAtAction("GetCitiesById", new { id = Cities.Id }, Cities);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new Cities(); }
    }

    //[HttpGet("IsUserDuplicate")]
    //public ActionResult<bool> IsUserDuplicate(string UserCode)
    //{
    //    try
    //    {
    //        return _CitiesRepo.IsUserDuplicate(UserCode);
    //    }
    //    catch (Exception ex) { APILogger.WriteLog(ex); return false; }
    //}

    //[HttpPost("ValidateLogin")]
    //public async Task<ActionResult<Cities>> ValidateLogin(Cities UserDetails)
    //{
    //    try
    //    {
    //        if (UserDetails == null || string.IsNullOrEmpty(UserDetails.UserName) || string.IsNullOrEmpty(UserDetails.Password))
    //            return Problem("Please provide Usercode & Password both");

    //        return await _CitiesRepo.ValidateLogin(UserDetails);
    //    }
    //    catch (Exception ex) { APILogger.WriteLog(ex); return new Cities(); }
    //}

    // PUT: api/Cities/5
    //[HttpPut("{id}")]
    //public async Task<IActionResult> PutCities(int id, Cities Cities)
    //{
    //    if (id != Cities.Id)
    //    {
    //        return BadRequest();
    //    }

    //    _context.Entry(Cities).State = EntityState.Modified;

    //    try
    //    {
    //        await _context.SaveChangesAsync();
    //    }
    //    catch (DbUpdateConcurrencyException)
    //    {
    //        if (!CitiesExists(id))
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

    // DELETE: api/Cities/5
    //[HttpDelete("{id}")]
    //public async Task<IActionResult> DeleteCities(int id)
    //{
    //    if (_context.Cities == null)
    //    {
    //        return NotFound();
    //    }
    //    var Cities = await _context.Cities.FindAsync(id);
    //    if (Cities == null)
    //    {
    //        return NotFound();
    //    }

    //    _context.Cities.Remove(Cities);
    //    await _context.SaveChangesAsync();

    //    return NoContent();
    //}

    //private bool CitiesExists(int id)
    //{
    //    return (_context.Cities?.Any(e => e.Id == id)).GetValueOrDefault();
    //}

}
