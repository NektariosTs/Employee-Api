//Models/EmployeeModel.cs

namespace EmployeesApi.Models
{
  public class Employee
  {
    public Guid Id { get; set; }
    public string? First_name { get; set; }
    public string? Last_name { get; set; }
    public string? Email { get; set; }
    public string? Position { get; set; }
    public string? Department { get; set; }
    public decimal Salary { get; set; }
    
    public ICollection<EmployeeSkill> EmployeeSkills { get; set; } = new List<EmployeeSkill>();
    
    //public int SkillId { get; set; };
  }
}