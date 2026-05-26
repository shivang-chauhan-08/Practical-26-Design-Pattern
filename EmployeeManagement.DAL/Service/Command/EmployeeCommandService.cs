using EmployeeManagement.DAL.Models.CommandModel;
using EmployeeManagement.DAL.Repository.Command;

namespace EmployeeManagement.DAL.Service.Command;

public class EmployeeCommandService : IEmployeeCommandService
{
    private readonly IEmployeeCommandRepository _commandRepo;

    public EmployeeCommandService(IEmployeeCommandRepository commandRepo)
    {
        _commandRepo = commandRepo;
    }
    
    public async Task CreateEmployee(EmployeeCommandModel model)
    {
        await _commandRepo.Create(model);
    }

    public async Task UpdateEmployee(int id, EmployeeCommandModel model)
    {
        await _commandRepo.Update(id, model);
    }

    public async Task DeleteEmployee(int id)
    {
        await _commandRepo.Delete(id);
    }
}