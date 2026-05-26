namespace EmployeeManagement.DAL.Models.QueryModel;

public class EmployeeQueryModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Salary { get; set; }
    public string DepartmentName { get; set; }
    public string EmailId { get; set; }
    public DateTime JoiningDate { get; set; }
    public bool Status { get; set; }
    public bool isDeleted { get; set; }
}