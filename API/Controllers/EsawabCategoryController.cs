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
public class EsawabCategoryController : ControllerBase
{
    private readonly IEsawabCategoryRepository _EsawabCategoryRepository;

    public EsawabCategoryController(IEsawabCategoryRepository EsawabCategoryRepository)
    {
        _EsawabCategoryRepository = EsawabCategoryRepository;
    }

    // GET: api/EsawabCategory
    [HttpGet("GetEsawabCategory")]
    public async Task<ActionResult<List<EsawabCategory>>> GetEsawabCategory()
    {
        try
        {
            return await _EsawabCategoryRepository.GetAll().ToListAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new List<EsawabCategory>();
        }
    }

    // GET: api/EsawabCategory/5
    [HttpGet("GetEsawabCategoryById")]
    public async Task<ActionResult<EsawabCategory>> GetEsawabCategoryById(int id)
    {
        var EsawabCategory = await _EsawabCategoryRepository.GetById(id);
        try
        {
            return EsawabCategory;

        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex); 
            return new EsawabCategory();
        }
    }

    // PUT: api/EsawabCategory/5
    [HttpPost("Update")]
    public async Task<ActionResult<EsawabCategory>> Update(EsawabCategory EsawabCategory)
    {
        try
        {
            if (EsawabCategory == null)
            {
                return Problem("Entity set 'dbcontext.EsawabCategory' is null.");
            }
            await _EsawabCategoryRepository.Update(EsawabCategory);
            return CreatedAtAction("GetEsawabCategory", new { id = EsawabCategory.Id }, EsawabCategory);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new EsawabCategory(); }
    }

    // POST: api/EsawabCategory
    [HttpPost("Create")]
    public async Task<ActionResult<EsawabCategory>> Create(EsawabCategory EsawabCategory)
    {
        try
        {
            if (EsawabCategory == null)
            {
                return Problem("Entity set 'dbcontext.EsawabCategory' is null.");
            }
            await _EsawabCategoryRepository.Create(EsawabCategory);
            return CreatedAtAction("GetEsawabCategory", new { id = EsawabCategory.Id }, EsawabCategory);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new EsawabCategory(); }
    }

}
    


// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754