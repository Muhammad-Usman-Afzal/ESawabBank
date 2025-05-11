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
public class DuaController : ControllerBase
{
    private readonly IDuaRepository _DuaRepository;

    public DuaController(IDuaRepository DuaRepository)
    {
        _DuaRepository = DuaRepository;
    }

    // GET: api/Dua
    [HttpGet("GetDua")]
    public async Task<ActionResult<List<Dua>>> GetDua()
    {
        try
        {
            return await _DuaRepository.GetAll().ToListAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new List<Dua>();
        }
    }

    // GET: api/Dua/5
    [HttpGet("GetDuaById")]
    public async Task<ActionResult<Dua>> GetDuaById(int id)
    {
        var Dua = await _DuaRepository.GetById(id);
        try
        {
            return Dua;

        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new Dua(); }
    }

    // PUT: api/Dua/5
    [HttpPost("Update")]
    public async Task<ActionResult<Dua>> Update(Dua Dua)
    {
        try
        {
            if (Dua == null)
            {
                return Problem("Entity set 'dbcontext.Dua' is null.");
            }
            await _DuaRepository.Update(Dua);
            return CreatedAtAction("GetDua", new { id = Dua.Id }, Dua);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new Dua(); }
    }

    // POST: api/Dua
    [HttpPost("Create")]
    public async Task<ActionResult<Dua>> Create(Dua Dua)
    {
        try
        {
            if (Dua == null)
            {
                return Problem("Entity set 'dbcontext.Dua' is null.");
            }
            await _DuaRepository.Create(Dua);
            return CreatedAtAction("GetDua", new { id = Dua.Id }, Dua);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new Dua(); }
    }

    [HttpGet("GetDuaByUser")]
    public async Task<ActionResult<List<Dua>>> GetDuaByUser(int UserId)
    {
        try
        {
            return await _DuaRepository.GetByCondition(x=>x.CreatedById==UserId).ToListAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new List<Dua>();
        }
    }

}