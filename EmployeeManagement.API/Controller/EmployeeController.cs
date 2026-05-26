using EmployeeManagement.DAL.Models.CommandModel;
using EmployeeManagement.DAL.Service.Command;
using EmployeeManagement.DAL.Service.Query;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controller;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeCommandService _cmdService;
    private readonly IEmployeeQueryService _queryService;

    public EmployeeController(IEmployeeCommandService cmdService, IEmployeeQueryService queryService)
    {
        _cmdService = cmdService;
        _queryService = queryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int? id)
    {
        if (id == null)
        {
            return Ok(await _queryService.GetAllEmployee());
        }

        return Ok(await _queryService.GetEmployeeById(id.Value));
    }

    [HttpPost]
    public async Task<IActionResult> Create(EmployeeCommandModel model)
    {
        await _cmdService.CreateEmployee(model);

        return Ok("Employee Created");
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> Create(int id, EmployeeCommandModel model)
    {
        await _cmdService.UpdateEmployee(id, model);

        return Ok("Employee Updated");
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Create(int id)
    {
        await _cmdService.DeleteEmployee(id);

        return Ok("Employee Deleted");
    }
}