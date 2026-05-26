using EmployeeManagement.DAL.Entities;

namespace EmployeeManagement.DAL.Models;

public class Department : BaseEntity
{
    public ICollection<Employee> Employees { get; set; }
}