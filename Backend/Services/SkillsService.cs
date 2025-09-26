using EmployeesApi.AppContext;
using EmployeesApi.Contracts;
using EmployeesApi.Interfaces;
using EmployeesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeesApi.Services;

public class SkillsService: ISkillService
{   
    private readonly ApplicationContext _context;
    private readonly ILogger<SkillsService> _logger;

    public SkillsService(ApplicationContext context, ILogger<SkillsService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<SkillResponse> AddSkillAsync(CreateSkillRequest createSkillRequest)
    {
        try
        {
            var skill = new Skill
            {
                Id = Guid.NewGuid(),
                Name = createSkillRequest.Name,
                Description = createSkillRequest.Description,
            };
            
            //add the skill to db
            _context.Skills.Add(skill);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Skill added successfully");
            
            // return the details of the created skill
            return new SkillResponse
            {
                Id = skill.Id,
                Name = skill.Name,
                Description = skill.Description
            };
        }
        catch (Exception e)
        {
            _logger.LogError($"Error adding skill: {e.Message}");
            throw;
        }
    }

    public async Task<IEnumerable<SkillResponse>> GetSkillsAsync()
    {
        try
        {
            //get all skills from database
            var skills = await _context.Skills.ToListAsync();
            
            //return the details of all skills
            
            return skills.Select(skills => new SkillResponse 
                { Id = skills.Id,
                    Name = skills.Name,
                    Description = skills.Description 
                });
        }
        catch (Exception e)
        {
            _logger.LogError($"Error skills:{e.Message }");
            throw;
        }
    }

    public Task<bool> DeleteSkillAsync(Guid id)
    {
        throw new NotImplementedException();
    }
}