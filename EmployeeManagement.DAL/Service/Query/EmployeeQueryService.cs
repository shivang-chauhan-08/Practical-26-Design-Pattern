using EmployeeManagement.DAL.Models.QueryModel;
using EmployeeManagement.DAL.Repository.Query;

namespace EmployeeManagement.DAL.Service.Query;

public class EmployeeQueryService : IEmployeeQueryService
{
    private readonly IEmployeeQueryRepository _queryRepo;

    public EmployeeQueryService(IEmployeeQueryRepository queryRepo)
    {
        _queryRepo = queryRepo;
    }

    public async Task<List<EmployeeQueryModel>> GetAllEmployee()
    {
        return await _queryRepo.GetAll();
    }

    public async Task<EmployeeQueryModel> GetEmployeeById(int id)
    {
        return await _queryRepo.GetById(id);
    }
}