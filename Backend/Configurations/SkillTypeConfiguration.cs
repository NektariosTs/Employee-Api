using EmployeesApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeesApi.Configurations;

public class SkillTypeConfiguration : IEntityTypeConfiguration<Skill>
{
    public void Configure(EntityTypeBuilder<Skill> builder)
    {
        builder.ToTable("Skills");
        
        builder.HasKey(s => s.Id);
        
        builder.Property(s => s.Id).ValueGeneratedOnAdd();
        builder.Property(s => s.Name).HasMaxLength(100).IsRequired();
        builder.Property(s => s.Description).HasMaxLength(100).IsRequired();


        builder.HasData(
            new Skill
            {
                Id = Guid.Parse("9a8b7c6d-5e4f-3210-9876-abcdef123456"),
                Name = "C#",
                Description = "Backend development",
            },
            new Skill
            {
                Id = Guid.Parse("1a2b3c4d-5e6f-7890-abcd-123456abcdef"),
                Name = "Java",
                Description = "Backend development",
            },
            new Skill
            {
                Id = Guid.Parse("2b3c4d5e-6f7a-8901-bcde-234567abcdef"),
                Name = "Angular",
                Description = "Frontend development",
            },
            new Skill
            {
                Id = Guid.Parse("3c4d5e6f-7a8b-9012-cdef-345678abcdef"),
                Name = "React",
                Description = "Frontend development",
            }
        );
    }
}