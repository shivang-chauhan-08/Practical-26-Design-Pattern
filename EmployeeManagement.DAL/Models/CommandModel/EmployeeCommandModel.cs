namespace EmployeeManagement.DAL.Models.CommandModel;

public class EmployeeCommandModel
{
    public string Name { get; set; }
    public decimal Salary { get; set; }
    public int DepartmentId { get; set; }
    public string EmailId { get; set; }
}