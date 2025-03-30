using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class EsawabDetailsController : ControllerBase
{
    private readonly IEsawabDetailsRepository _EsawabDetailsRepository;

    public EsawabDetailsController(IEsawabDetailsRepository EsawabDetailsRepository)
    {
        _EsawabDetailsRepository = EsawabDetailsRepository;
    }

    // GET: api/EsawabDetails
    [HttpGet("GetEsawabDetails")]
    public async Task<ActionResult<List<EsawabDetails>>> GetEsawabDetails()
    {
        try
        {
            return await _EsawabDetailsRepository.GetAll().ToListAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new List<EsawabDetails>();
        }
    }

    // GET: api/EsawabDetails/5
    [HttpGet("GetEsawabDetailsById")]
    public async Task<ActionResult<EsawabDetails>> GetEsawabDetailsById(int id)
    {
        var EsawabDetails = await _EsawabDetailsRepository.GetById(id);
        try
        {
            return EsawabDetails;

        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex); 
            return new EsawabDetails();
        }
    }

    [HttpGet("GetEsawabDetailsBySubCategory")]
    public async Task<ActionResult<List<EsawabDetails>>> GetEsawabDetailsBySubCategory(int SubCatId)
    {
        var EsawabbySubCategory = await _EsawabDetailsRepository.GetByCondition(x => x.SubCatId == SubCatId).ToListAsync();
        try
        {
            return Ok(EsawabbySubCategory);

        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new List<EsawabDetails>();
        }
    }

    // PUT: api/EsawabDetails/5
    [HttpPost("Update")]
    public async Task<ActionResult<EsawabDetails>> Update(EsawabDetails EsawabDetails)
    {
        try
        {
            if (EsawabDetails == null)
            {
                return Problem("Entity set 'dbcontext.EsawabDetails' is null.");
            }
            await _EsawabDetailsRepository.Update(EsawabDetails);
            return CreatedAtAction("GetEsawabDetails", new { id = EsawabDetails.Id }, EsawabDetails);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new EsawabDetails(); }
    }

    // POST: api/EsawabDetails
    [HttpPost("Create")]
    public async Task<ActionResult<EsawabDetails>> Create(EsawabDetails EsawabDetails)
    {
        try
        {
            if (EsawabDetails == null)
            {
                return Problem("Entity set 'dbcontext.EsawabDetails' is null.");
            }
            await _EsawabDetailsRepository.Create(EsawabDetails);
            return CreatedAtAction("GetEsawabDetails", new { id = EsawabDetails.Id }, EsawabDetails);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new EsawabDetails(); }
    }

}
    


// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754