using EmployeeManagement.DAL.Models.QueryModel;

namespace EmployeeManagement.DAL.Repository.Query;

public interface IEmployeeQueryRepository
{
    Task<List<EmployeeQueryModel>> GetAll();
    Task<EmployeeQueryModel> GetById(int id);
}