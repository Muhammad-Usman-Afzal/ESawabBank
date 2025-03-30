using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class LawahikeenController : ControllerBase
{
    private readonly ILawahikeenRepository _LawahikeenRepository;

    public LawahikeenController(ILawahikeenRepository LawahikeenRepository)
    {
        _LawahikeenRepository = LawahikeenRepository;
    }

    // GET: api/Lawahikeen
    [HttpGet("GetLawahikeen")]
    public async Task<ActionResult<List<Lawahikeen>>> GetLawahikeen()
    {
        try
        {
            return await _LawahikeenRepository.GetAll().ToListAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new List<Lawahikeen>();
        }
    }

    // GET: api/Lawahikeen/5
    [HttpGet("GetLawahikeenById")]
    public async Task<ActionResult<Lawahikeen>> GetLawahikeenById(int id)
    {
        var Lawahikeen = await _LawahikeenRepository.GetById(id);
        try
        {
            return Lawahikeen;

        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex); 
            return new Lawahikeen();
        }
    }

    // PUT: api/Lawahikeen/5
    [HttpPost("Update")]
    public async Task<ActionResult<Lawahikeen>> Update(Lawahikeen Lawahikeen)
    {
        try
        {
            if (Lawahikeen == null)
            {
                return Problem("Entity set 'dbcontext.Lawahikeen' is null.");
            }
            await _LawahikeenRepository.Update(Lawahikeen);
            return CreatedAtAction("GetLawahikeen", new { id = Lawahikeen.Id }, Lawahikeen);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new Lawahikeen(); }
    }

    // POST: api/Lawahikeen
    [HttpPost("Create")]
    public async Task<ActionResult<Lawahikeen>> Create(Lawahikeen Lawahikeen)
    {
        try
        {
            if (Lawahikeen == null)
            {
                return Problem("Entity set 'dbcontext.Lawahikeen' is null.");
            }
            await _LawahikeenRepository.Create(Lawahikeen);
            return CreatedAtAction("GetLawahikeen", new { id = Lawahikeen.Id }, Lawahikeen);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new Lawahikeen(); }
    }

}
    


// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754