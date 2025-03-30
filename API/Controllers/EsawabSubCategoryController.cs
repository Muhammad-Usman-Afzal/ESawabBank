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
public class EsawabSubCategoryController : ControllerBase
{
    private readonly IEsawabSubCategoryRepository _EsawabSubCategoryRepository;

    public EsawabSubCategoryController(IEsawabSubCategoryRepository EsawabSubCategoryRepository)
    {
        _EsawabSubCategoryRepository = EsawabSubCategoryRepository;
    }

    // GET: api/EsawabSubCategory
    [HttpGet("GetEsawabSubCategory")]
    public async Task<ActionResult<List<EsawabSubCategory>>> GetEsawabSubCategory()
    {
        try
        {
            return await _EsawabSubCategoryRepository.GetAll().ToListAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new List<EsawabSubCategory>();
        }
    }

    // GET: api/EsawabSubCategory/5
    [HttpGet("GetEsawabSubCategoryById")]
    public async Task<ActionResult<EsawabSubCategory>> GetEsawabSubCategoryById(int id)
    {
        var EsawabSubCategory = await _EsawabSubCategoryRepository.GetById(id);
        try
        {
            return EsawabSubCategory;

        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex); 
            return new EsawabSubCategory();
        }
    }

    [HttpGet("GetEsawabSubCategoryByCategory")]
    public async Task<ActionResult<List<EsawabSubCategory>>> GetEsawabSubCategoryByCategory(int CatId)
    {
        var EsawabSubCategory = await _EsawabSubCategoryRepository.GetByCondition(x=>x.CatId == CatId).ToListAsync();
        try
        {
            return Ok(EsawabSubCategory);

        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new List<EsawabSubCategory>();
        }
    }

    // PUT: api/EsawabSubCategory/5
    [HttpPost("Update")]
    public async Task<ActionResult<EsawabSubCategory>> Update(EsawabSubCategory EsawabSubCategory)
    {
        try
        {
            if (EsawabSubCategory == null)
            {
                return Problem("Entity set 'dbcontext.EsawabSubCategory' is null.");
            }
            await _EsawabSubCategoryRepository.Update(EsawabSubCategory);
            return CreatedAtAction("GetEsawabSubCategory", new { id = EsawabSubCategory.Id }, EsawabSubCategory);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new EsawabSubCategory(); }
    }

    // POST: api/EsawabSubCategory
    [HttpPost("Create")]
    public async Task<ActionResult<EsawabSubCategory>> Create(EsawabSubCategory EsawabSubCategory)
    {
        try
        {
            if (EsawabSubCategory == null)
            {
                return Problem("Entity set 'dbcontext.EsawabSubCategory' is null.");
            }
            await _EsawabSubCategoryRepository.Create(EsawabSubCategory);
            return CreatedAtAction("GetEsawabSubCategory", new { id = EsawabSubCategory.Id }, EsawabSubCategory);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new EsawabSubCategory(); }
    }

}
    


// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754