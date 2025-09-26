using EmployeesApi.Contracts;
using EmployeesApi.Models;

namespace EmployeesApi.Interfaces;

public interface ISkillService
{
    Task<SkillResponse> AddSkillAsync(CreateSkillRequest createSkillRequest);
    Task<IEnumerable<SkillResponse>> GetSkillsAsync();
    
    Task<bool> DeleteSkillAsync(Guid id);
}