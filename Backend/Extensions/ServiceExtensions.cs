using System.Reflection;
using EmployeesApi.AppContext;
using EmployeesApi.Exceptions;
using EmployeesApi.Interfaces;
using EmployeesApi.Services;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EmployeesApi.Extensions
{
  public static class ServiceExtensions
  {
    public static void AddApplicationServices(this IHostApplicationBuilder builder)
    {
      if (builder == null) throw new ArgumentNullException(nameof(builder));
      if (builder.Configuration == null) throw new ArgumentNullException(nameof(builder.Configuration));

      builder.Services.AddDbContext<ApplicationContext>(configure =>
      {
        configure.UseSqlServer(builder.Configuration.GetConnectionString("sqlConnection"));
      });

      builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
      builder.Services.AddScoped<IEmployeeService, EmployeeService>();
      builder.Services.AddScoped<ISkillService, SkillsService> ();

      builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
      
      builder.Services.AddProblemDetails();
    }
  }

}