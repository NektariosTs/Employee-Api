//Contracts/EmployeeResponse.cs

namespace EmployeesApi.Contracts
{
  public class EmployeeResponse
  {
    public Guid Id { get; set; }
    public string? First_name { get; set; }
    public string? Last_name { get; set; }
    public string? Email { get; set; }
    public string? Position { get; set; }
    public string? Department { get; set; }
    public decimal Salary { get; set; }
    
    public List<SkillResponse> Skills { get; set; } = new List<SkillResponse>();
  }
}