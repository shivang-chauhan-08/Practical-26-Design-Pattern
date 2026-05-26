using EmployeeManagement.DAL.Data;
using EmployeeManagement.DAL.Models.QueryModel;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.DAL.Repository.Query;

public class EmployeeQueryRepository : IEmployeeQueryRepository
{
    private readonly ApplicationDBContext _context;

    public EmployeeQueryRepository(ApplicationDBContext context)
    {
        _context = context;
    }

    public async Task<List<EmployeeQueryModel>> GetAll()
    {
        var employees = await _context.Employees
            .Where(x => x.IsDeleted == false)
            .Select(x => new EmployeeQueryModel
            {
                Id = x.Id,
                Name = x.Name,
                Salary = x.Salary,
                EmailId = x.EmailId,
                JoiningDate = x.JoiningDate,
                Status = x.Status,
                DepartmentName =
                    x.DepartmentId == 1 ? "IT" :
                    x.DepartmentId == 2 ? "HR" :
                    x.DepartmentId == 3 ? "Admin" :
                    x.DepartmentId == 4 ? "Sales" :
                    "On-site"
            }).ToListAsync();

        return employees;
    }

    public async Task<EmployeeQueryModel> GetById(int id)
    {
        var employee = await _context.Employees
            .Where(x => x.IsDeleted == false && x.Id == id)
            .Select(x => new EmployeeQueryModel
            {
                Id = x.Id,
                Name = x.Name,
                Salary = x.Salary,
                EmailId = x.EmailId,
                JoiningDate = x.JoiningDate,
                Status = x.Status
            }).FirstOrDefaultAsync();

        return employee;
    }
}