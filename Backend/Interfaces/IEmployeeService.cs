//Interface/IEmployee.cs

using EmployeesApi.Contracts;

namespace EmployeesApi.Interfaces
{
    public interface IEmployeeService
    {
        Task<EmployeeResponse> AddEmployeeAsync(CreateEmployeeRequest createEmployeeRequest);
        
        Task<IEnumerable<EmployeeResponse>> GetEmployeeAsync();
        Task<EmployeeResponse> GetEmployeeByIdAsync(Guid id);
        Task<EmployeeResponse> UpdateEmployeeAsync(Guid id, UpdateEmployeeRequest updateEmployeeRequest);
        Task<bool> DeleteEmployeeAsync(Guid id);
    }
}