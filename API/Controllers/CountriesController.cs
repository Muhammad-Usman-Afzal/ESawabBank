namespace API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CountriesController : ControllerBase
{
    private readonly ICountriesRepo _CountriesRepo;

    public CountriesController(ICountriesRepo CountriesRepo)
    {
        _CountriesRepo = CountriesRepo;
    }

    [Route("GetAllCountries")]
    [HttpGet]
    public async Task<ActionResult<List<Countries>>> GetAllCountries()
    {
        try
        {
            return await _CountriesRepo.GetAll().ToListAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new List<Countries>();
        }
    }

    [HttpGet("GetCountriesById")]
    public async Task<ActionResult<Countries>> GetCountriesById(int id)
    {
        try
        {
            return await _CountriesRepo.GetById(id) ?? new Countries();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new Countries();
        }
    }


    [HttpPost("Create")]
    public async Task<ActionResult<Countries>> Create(Countries Countries)
    {
        try
        {
            if (Countries == null)
            {
                return Problem("Entity set 'PTSContext.Countries'  is null.");
            }

            await _CountriesRepo.Create(Countries);

            return CreatedAtAction("GetCountriesById", new { id = Countries.Id }, Countries);
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new Countries();
        }
    }

    [HttpPost("Update")]
    public async Task<ActionResult<Countries>> Update(Countries Countries)
    {
        try
        {
            if (Countries == null)
            {
                return Problem("Entity set 'PTSContext.Countries'  is null.");
            }

            await _CountriesRepo.Update(Countries);

            return CreatedAtAction("GetCountriesById", new { id = Countries.Id }, Countries);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new Countries(); }
    }

    //[HttpGet("IsUserDuplicate")]
    //public ActionResult<bool> IsUserDuplicate(string UserCode)
    //{
    //    try
    //    {
    //        return _CountriesRepo.IsUserDuplicate(UserCode);
    //    }
    //    catch (Exception ex) { APILogger.WriteLog(ex); return false; }
    //}

    //[HttpPost("ValidateLogin")]
    //public async Task<ActionResult<Countries>> ValidateLogin(Countries UserDetails)
    //{
    //    try
    //    {
    //        if (UserDetails == null || string.IsNullOrEmpty(UserDetails.UserName) || string.IsNullOrEmpty(UserDetails.Password))
    //            return Problem("Please provide Usercode & Password both");

    //        return await _CountriesRepo.ValidateLogin(UserDetails);
    //    }
    //    catch (Exception ex) { APILogger.WriteLog(ex); return new Countries(); }
    //}
    
    // PUT: api/Countries/5
    //[HttpPut("{id}")]
    //public async Task<IActionResult> PutCountries(int id, Countries Countries)
    //{
    //    if (id != Countries.Id)
    //    {
    //        return BadRequest();
    //    }

    //    _context.Entry(Countries).State = EntityState.Modified;

    //    try
    //    {
    //        await _context.SaveChangesAsync();
    //    }
    //    catch (DbUpdateConcurrencyException)
    //    {
    //        if (!CountriesExists(id))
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

    // DELETE: api/Countries/5
    //[HttpDelete("{id}")]
    //public async Task<IActionResult> DeleteCountries(int id)
    //{
    //    if (_context.Countries == null)
    //    {
    //        return NotFound();
    //    }
    //    var Countries = await _context.Countries.FindAsync(id);
    //    if (Countries == null)
    //    {
    //        return NotFound();
    //    }

    //    _context.Countries.Remove(Countries);
    //    await _context.SaveChangesAsync();

    //    return NoContent();
    //}

    //private bool CountriesExists(int id)
    //{
    //    return (_context.Countries?.Any(e => e.Id == id)).GetValueOrDefault();
    //}

}
