using EmployeesApi.Contracts;
using EmployeesApi.Interfaces;

namespace EmployeesApi.Endpoints;

public static class EmployeeEndpoints
{
    public static IEndpointRouteBuilder MapEmployeeEndpoint(this IEndpointRouteBuilder app)
    {
        //endpoint to add a new employee
        app.MapPost("/employees",
                           async (CreateEmployeeRequest createEmployeeRequest, IEmployeeService employeeService) =>
                           {
                               var result = await employeeService.AddEmployeeAsync(createEmployeeRequest);
                               return Results.Created($"employees/{result.Id}", result);
                           });
        
        //endpoint to get all employee
        app.MapGet("/employees", async (IEmployeeService employeeService) =>
        {
            var result = await employeeService.GetEmployeeAsync();
            return Results.Ok(result);
        });
        
        //endpoint to get a employee ID
        app.MapGet("/employees/{id:guid}", async (Guid id, IEmployeeService employeeService) =>
        {
            var result = await employeeService.GetEmployeeByIdAsync(id);
            return result != null ? Results.Ok(result) : Results.NotFound();
        });

        app.MapPut("/employees/{id:guid}",
            async (Guid id, UpdateEmployeeRequest updateEmployeeRequest, IEmployeeService employeeService) =>
            {
                var result = await employeeService.UpdateEmployeeAsync(id, updateEmployeeRequest);
                return result != null ? Results.Ok(result) : Results.NotFound();
            }
        );

        app.MapDelete("/employees/{id:guid}", async (Guid id, IEmployeeService employeeService) =>
        {
            var result = await employeeService.DeleteEmployeeAsync(id);
            return result ? Results.NoContent() : Results.NotFound();
        });
        
        return app;
    }
}