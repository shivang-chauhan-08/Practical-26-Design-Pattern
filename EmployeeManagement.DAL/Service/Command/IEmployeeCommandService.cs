using EmployeeManagement.DAL.Models.CommandModel;

namespace EmployeeManagement.DAL.Service.Command;

public interface IEmployeeCommandService
{
    Task CreateEmployee(EmployeeCommandModel model);
    Task UpdateEmployee(int id, EmployeeCommandModel model);
    Task DeleteEmployee(int id);
}