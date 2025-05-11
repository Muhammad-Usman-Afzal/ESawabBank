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
public class EssaleSawabController : ControllerBase
{
    private readonly IEssaleSawabRepository _EssaleSawabRepository;

    public EssaleSawabController(IEssaleSawabRepository EssaleSawabRepository)
    {
        _EssaleSawabRepository = EssaleSawabRepository;
    }

    // GET: api/EssaleSawab
    [HttpGet("GetEssaleSawab")]
    public async Task<ActionResult<List<EssaleSawab>>> GetEssaleSawab()
    {
        try
        {
            return await _EssaleSawabRepository.GetAll().ToListAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new List<EssaleSawab>();
        }
    }

    // GET: api/EssaleSawab/5
    [HttpGet("GetEssaleSawabById")]
    public async Task<ActionResult<EssaleSawab>> GetEssaleSawabById(int id)
    {
        var EssaleSawab = await _EssaleSawabRepository.GetById(id);
        try
        {
            return EssaleSawab;

        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex); 
            return new EssaleSawab();
        }
    }

    // PUT: api/EssaleSawab/5
    [HttpPost("Update")]
    public async Task<ActionResult<EssaleSawab>> Update(EssaleSawab EssaleSawab)
    {
        try
        {
            if (EssaleSawab == null)
            {
                return Problem("Entity set 'dbcontext.EssaleSawab' is null.");
            }
            await _EssaleSawabRepository.Update(EssaleSawab);
            return CreatedAtAction("GetEssaleSawab", new { id = EssaleSawab.Id }, EssaleSawab);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new EssaleSawab(); }
    }

    // POST: api/EssaleSawab
    [HttpPost("Create")]
    public async Task<ActionResult<EssaleSawab>> Create(EssaleSawab EssaleSawab)
    {
        try
        {
            if (EssaleSawab == null)
            {
                return Problem("Entity set 'dbcontext.EssaleSawab' is null.");
            }
            await _EssaleSawabRepository.Create(EssaleSawab);
            return CreatedAtAction("GetEssaleSawab", new { id = EssaleSawab.Id }, EssaleSawab);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new EssaleSawab(); }
    }

    [HttpGet("GetEssaleSawabByUser")]
    public async Task<ActionResult<List<EssaleSawab>>> GetEssaleSawabByUser(int UserId)
    {
        try
        {
            return await _EssaleSawabRepository.GetByCondition(x => x.CreatedById == UserId).ToListAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new List<EssaleSawab>();
        }
    }

}
    


// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754