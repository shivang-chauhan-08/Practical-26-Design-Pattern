using EmployeeManagement.DAL.Models.QueryModel;

namespace EmployeeManagement.DAL.Service.Query;

public interface IEmployeeQueryService
{
    Task<List<EmployeeQueryModel>> GetAllEmployee();
    Task<EmployeeQueryModel> GetEmployeeById(int id);
}