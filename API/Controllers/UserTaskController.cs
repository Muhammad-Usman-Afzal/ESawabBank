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
public class UserTaskController : ControllerBase
{
    private readonly IUserTaskRepository _UserTaskRepository;

    public UserTaskController(IUserTaskRepository UserTaskRepository)
    {
        _UserTaskRepository = UserTaskRepository;
    }

    // GET: api/UserTask
    [HttpGet("GetUserTask")]
    public async Task<ActionResult<List<UserTask>>> GetUserTask()
    {
        try
        {
            return await _UserTaskRepository.GetAll().ToListAsync();
        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex);
            return new List<UserTask>();
        }
    }

    // GET: api/UserTask/5
    [HttpGet("GetUserTaskById")]
    public async Task<ActionResult<UserTask>> GetUserTaskById(int id)
    {
        var UserTask = await _UserTaskRepository.GetById(id);
        try
        {
            return UserTask;

        }
        catch (Exception ex)
        {
            APILogger.WriteLog(ex); 
            return new UserTask();
        }
    }

    // PUT: api/UserTask/5
    [HttpPost("Update")]
    public async Task<ActionResult<UserTask>> Update(UserTask UserTask)
    {
        try
        {
            if (UserTask == null)
            {
                return Problem("Entity set 'dbcontext.UserTask' is null.");
            }
            await _UserTaskRepository.Update(UserTask);
            return CreatedAtAction("GetUserTask", new { id = UserTask.Id }, UserTask);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new UserTask(); }
    }

    // POST: api/UserTask
    [HttpPost("Create")]
    public async Task<ActionResult<UserTask>> Create(UserTask UserTask)
    {
        try
        {
            if (UserTask == null)
            {
                return Problem("Entity set 'dbcontext.UserTask' is null.");
            }
            await _UserTaskRepository.Create(UserTask);
            return CreatedAtAction("GetUserTask", new { id = UserTask.Id }, UserTask);
        }
        catch (Exception ex) { APILogger.WriteLog(ex); return new UserTask(); }
    }

}
    


// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754