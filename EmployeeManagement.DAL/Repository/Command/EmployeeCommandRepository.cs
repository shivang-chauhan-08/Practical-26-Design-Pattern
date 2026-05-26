using EmployeeManagement.DAL.Data;
using EmployeeManagement.DAL.Entities;
using EmployeeManagement.DAL.Models.CommandModel;

namespace EmployeeManagement.DAL.Repository.Command;

public class EmployeeCommandRepository : IEmployeeCommandRepository
{
    private readonly ApplicationDBContext _context;

    public EmployeeCommandRepository(ApplicationDBContext context)
    {
        _context = context;
    }

    public async Task Create(EmployeeCommandModel model)
    {
        Employee employee = new Employee()
        {
            Name = model.Name,
            Salary = model.Salary,
            DepartmentId = model.DepartmentId,
            EmailId = model.EmailId
        };

        await _context.Employees.AddAsync(employee);
        await _context.SaveChangesAsync();
    }
    
    public async Task Update(int id, EmployeeCommandModel model)
    {
        var employee = await _context.Employees.FindAsync(id);

        if (employee != null)
        {
            employee.Name = model.Name;
            employee.Salary = model.Salary;
            employee.DepartmentId = model.DepartmentId;
            employee.EmailId = model.EmailId;
            
            await _context.SaveChangesAsync();
        }
    }
    
    public async Task Delete(int id)
    {
        var employee = await _context.Employees.FindAsync(id);

        if (employee != null)
        {
            employee.Status = false;
            employee.IsDeleted = true;
            
            await _context.SaveChangesAsync();
        }
    }
}