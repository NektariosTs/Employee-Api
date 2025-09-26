using EmployeesApi.Contracts;
using EmployeesApi.Interfaces;

namespace EmployeesApi.Endpoints;

public static class SkillsEndpoints
{
    public static IEndpointRouteBuilder MapSkillsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/skills",
                     async (CreateSkillRequest createSkillRequest, ISkillService skillService) =>
                    {
                        var result = await skillService.AddSkillAsync(createSkillRequest);
                         return Results.Created($"skills/{result.Id}", result);
                     });
        
        //get all skill
        app.MapGet("/skills", async (ISkillService skillService) =>
        {
            var result = await skillService.GetSkillsAsync();
            return Results.Ok(result);
        });
        
        
        
        
    return app;    
    }
    
}