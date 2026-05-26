using EmployeeManagement.DAL.Models.CommandModel;

namespace EmployeeManagement.DAL.Repository.Command;

public interface IEmployeeCommandRepository
{
    Task Create(EmployeeCommandModel model);
    Task Update(int id, EmployeeCommandModel model);
    Task Delete(int id);
}