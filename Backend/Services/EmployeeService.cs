//Services/EmployeeService.cs


using EmployeesApi.AppContext;
using EmployeesApi.Contracts;
using EmployeesApi.Interfaces;
using EmployeesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeesApi.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationContext _context;
        private readonly ILogger<EmployeeService> _logger;

        public EmployeeService(ApplicationContext context, ILogger<EmployeeService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<EmployeeResponse> AddEmployeeAsync(CreateEmployeeRequest createEmployeeRequest)
        {
            try
            {
                var employee = new Employee
                {
                    Department = createEmployeeRequest.Department,
                    Email = createEmployeeRequest.Email,
                    First_name = createEmployeeRequest.First_name,
                    Last_name = createEmployeeRequest.Last_name,
                    Position = createEmployeeRequest.Position,
                    Salary = createEmployeeRequest.Salary,
                };
                
                //load skills
                var skills = await _context.Skills
                    .Where(s => createEmployeeRequest.Skills.Contains(s.Id))
                    .ToListAsync();
                
                //connection skills and employees
                employee.EmployeeSkills = skills
                    .Select(s => new EmployeeSkill {SkillId = s.Id})
                    .ToList();

                _context.Employees.Add(employee);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Employee added");

                return new EmployeeResponse
                {
                    Id = employee.Id,
                    Email = employee.Email,
                    First_name = employee.First_name,
                    Last_name = employee.Last_name,
                    Position = employee.Position,
                    Salary = employee.Salary,
                    Skills = skills.Select(s => new SkillResponse
                    {
                        Id = s.Id,
                        Name = s.Name,
                        Description = s.Description,
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error adding employee:{ex.Message}");
                throw;
            }
        }


        public async Task<bool> DeleteEmployeeAsync(Guid id)
        {
            try
            {
                //find the employee by Id
                var employee = await _context.Employees
                    .Include(e => e.EmployeeSkills)
                    .FirstOrDefaultAsync(e => e.Id == id);
                    
                if (employee == null)
                {
                    _logger.LogWarning($"Employee with id:{id} not found");
                    return false;
                }

                //deleting the relations
                if (employee.EmployeeSkills.Any())
                {
                    _context.EmployeeSkills.RemoveRange(employee.EmployeeSkills);
                }

                //remove the employee from database
                _context.Employees.Remove(employee);
                
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Employee with id:{id} deleted");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting employee:{ex.Message}");
                throw;
            }
        }

        public async Task<EmployeeResponse> GetEmployeeByIdAsync(Guid id)
        {
            try
            {
                //Find the employee by its ID
                var employee = await _context.Employees
                        .Include(e => e.EmployeeSkills)
                        .ThenInclude(es => es.Skill)
                        .FirstOrDefaultAsync(e => e.Id == id);

                if (employee == null)
                {
                    _logger.LogWarning($"Employee with ID {id} not found");
                    return null;
                }

                //return the details of the employee
                return new EmployeeResponse
                {
                    Id = employee.Id,
                    Department = employee.Department,
                    Email = employee.Email,
                    First_name = employee.First_name,
                    Last_name = employee.Last_name,
                    Position = employee.Position,
                    Salary = employee.Salary, 
                    Skills = employee.EmployeeSkills
                           .Select(es => new SkillResponse()
                           {
                               Id = es.Skill.Id,
                               Name = es.Skill.Name,
                               Description = es.Skill.Description
                           })
                           .ToList()
                };
                
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving employee:{ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<EmployeeResponse>> GetEmployeeAsync()
        {
            try
            {
                //Get all employees from database
                var employees = await _context.Employees
                    .Include(e => e.EmployeeSkills)
                    .ThenInclude(es => es.Skill)
                    .ToListAsync();

                //return the details of all employees
                return employees.Select(employee => new EmployeeResponse
                    {
                        Id = employee.Id,
                        Email = employee.Email,
                        First_name = employee.First_name,
                        Last_name = employee.Last_name,
                        Department = employee.Department,
                        Position = employee.Position,
                        Salary = employee.Salary,
                        Skills = employee.EmployeeSkills
                            .Select(es => new SkillResponse()
                            {
                                Id = es.Skill.Id,
                                Name = es.Skill.Name,
                                Description = es.Skill.Description
                            })
                            .ToList()
                    }
                ).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving employees:{ex.Message}");
                throw;
            }
        }

        public async Task<EmployeeResponse> UpdateEmployeeAsync(Guid id, UpdateEmployeeRequest updateEmployeeRequest)
        {
            try
            {
                //Find the existing employee by ID
                var existingEmployee = await _context.Employees
                    .Include(e => e.EmployeeSkills)
                    .ThenInclude(es => es.Skill)
                    .FirstOrDefaultAsync(e => e.Id == id);
                
                if (existingEmployee == null)
                {
                    _logger.LogWarning($"Employee with ID {id} not found");
                    return null;
                }

                //Update the employee details
                existingEmployee.First_name = updateEmployeeRequest.First_name;
                existingEmployee.Last_name = updateEmployeeRequest.Last_name;
                existingEmployee.Department = updateEmployeeRequest.Department;
                existingEmployee.Email = updateEmployeeRequest.Email;
                existingEmployee.Salary = updateEmployeeRequest.Salary;
                existingEmployee.Position = updateEmployeeRequest.Position;
                
                //find skills
                var skills = await _context.Skills
                    .Where(s => updateEmployeeRequest.Skills.Contains(s.Id))
                    .ToListAsync();
                
                existingEmployee.EmployeeSkills.Clear();
                
                //add the new employeeSkill
                existingEmployee.EmployeeSkills = skills
                    .Select(s => new EmployeeSkill {SkillId = s.Id})
                    .ToList();

                //Save the changes to the database
                await _context.SaveChangesAsync();
                _logger.LogInformation("Employee updated successfully.!");

                //return the details of the update employee
                return new EmployeeResponse
                {
                    Id = existingEmployee.Id,
                    Email = existingEmployee.Email,
                    First_name = existingEmployee.First_name,
                    Last_name = existingEmployee.Last_name,
                    Department = existingEmployee.Department,
                    Position = existingEmployee.Position,
                    Salary = existingEmployee.Salary,
                    Skills = skills.Select(s => new SkillResponse
                    {
                        Id = s.Id,
                        Name = s.Name,
                        Description = s.Description,
                    }).ToList()
                };
            }
            catch (Exception e)
            {
                _logger.LogError($"Error updating employee:{e.Message}");
                throw;
            }
        }
    }
}