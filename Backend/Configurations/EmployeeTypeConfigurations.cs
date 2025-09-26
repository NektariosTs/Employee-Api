using EmployeesApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeesApi.Configurations;

public class EmployeeTypeConfigurations : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Id).ValueGeneratedOnAdd();
        builder.Property(e => e.First_name).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Last_name).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Email).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Department).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Position).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Salary)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.HasData(
            new Employee
            {
                Id = Guid.Parse("3f5c2297-1f2b-4d5e-8a7f-9b3e24e31a45"),
                First_name = "nektarios",
                Last_name = "Tsagkaris",
                Email = "nektarios@gmail.com",
                Department = "IT",
                Position = "junior developer",
                Salary = 5000,

            },
            new Employee
            {
                Id = Guid.Parse("4d6a8b2c-7e3f-47f9-a2b5-6c9f3f123456"),
                First_name = "kostas",
                Last_name = "kostakis",
                Email = "kostas@gmail.com",
                Department = "IT",
                Position = "mid developer",
                Salary = 10000,

            },
            new Employee
            {
                Id = Guid.Parse("7e1a2b3c-4f5d-6789-abcd-1234567890ef"),
                First_name = "giannis",
                Last_name = "gianakis",
                Email = "gianis@gmail.com",
                Department = "IT",
                Position = "senior developer",
                Salary = 15000,

            }
            );

       /* builder.OwnsMany(e => e.Skills).HasData(
            new Skill
            {
                Id = Guid.NewGuid(), Name = "Java", Description = "Java skill", EmployeeId = employeeId
            });*/

    }
}