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
public class SawabRequestController : ControllerBase
{
    private readonly ISawabRequestRepository _SawabRequestRepository;

    public SawabRequestController(ISawabRequestRepository SawabRequestRepository)
    {
        _SawabRequestRepository = SawabRequestRepository;
    }

    // GET: api/SawabRequest
    [HttpGet("GetSawabRequest")]
    public async Task<ActionResult<List<SawabRequest>>> GetSawabRequest()
    {
        try
        {
            return await _SawabRequestRepository.GetAll().ToListAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new List<SawabRequest>();
        }
    }

    // GET: api/SawabRequest/5
    [HttpGet("GetSawabRequestById")]
    public async Task<ActionResult<SawabRequest>> GetSawabRequestById(int id)
    {
        var SawabRequest = await _SawabRequestRepository.GetById(id);
        try
        {
            return SawabRequest;

        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex); 
            return new SawabRequest();
        }
    }

    // PUT: api/SawabRequest/5
    [HttpPost("Update")]
    public async Task<ActionResult<SawabRequest>> Update(SawabRequest SawabRequest)
    {
        try
        {
            if (SawabRequest == null)
            {
                return Problem("Entity set 'dbcontext.SawabRequest' is null.");
            }
            await _SawabRequestRepository.Update(SawabRequest);
            return CreatedAtAction("GetSawabRequest", new { id = SawabRequest.Id }, SawabRequest);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new SawabRequest(); }
    }

    // POST: api/SawabRequest
    [HttpPost("Create")]
    public async Task<ActionResult<SawabRequest>> Create(SawabRequest SawabRequest)
    {
        try
        {
            if (SawabRequest == null)
            {
                return Problem("Entity set 'dbcontext.SawabRequest' is null.");
            }
            await _SawabRequestRepository.Create(SawabRequest);
            return CreatedAtAction("GetSawabRequest", new { id = SawabRequest.Id }, SawabRequest);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new SawabRequest(); }
    }

    [HttpGet("GetSawabRequestByUser")]
    public async Task<ActionResult<List<SawabRequest>>> GetSawabRequestByUser(int UserId)
    {
        try
        {
            return await _SawabRequestRepository.GetByCondition(x => x.CreatedById == UserId).ToListAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new List<SawabRequest>();
        }
    }

}
    


// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754