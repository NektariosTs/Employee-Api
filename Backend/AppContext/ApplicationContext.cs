using EmployeesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeesApi.AppContext
{
  public class ApplicationContext(DbContextOptions<ApplicationContext> options) : DbContext(options)
  {
    private const string DefaultSchema = "employeesApi";

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Skill> Skills { get; set; }
    
    public DbSet<EmployeeSkill> EmployeeSkills { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      base.OnModelCreating(modelBuilder);
      modelBuilder.HasDefaultSchema(DefaultSchema);

      modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationContext).Assembly);

     // modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationContext).Assembly);
    }

  }
}