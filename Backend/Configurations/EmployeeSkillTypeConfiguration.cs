using EmployeesApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeesApi.Configurations;

public class EmployeeSkillTypeConfiguration : IEntityTypeConfiguration<EmployeeSkill>
{
    public void Configure(EntityTypeBuilder<EmployeeSkill> builder)
    {
        builder.ToTable("EmployeeSkill");

        builder.HasKey(es => new { es.EmployeeId, es.SkillId });

        builder.HasOne(es => es.Employee)
            .WithMany(e => e.EmployeeSkills)
            .HasForeignKey(es => es.EmployeeId);

        builder.HasOne(es => es.Skill)
            .WithMany(s => s.EmployeeSkills)
            .HasForeignKey(es => es.SkillId);

        builder.HasData(
            new EmployeeSkill
            {
                EmployeeId = Guid.Parse("3f5c2297-1f2b-4d5e-8a7f-9b3e24e31a45"),
                SkillId = Guid.Parse("9a8b7c6d-5e4f-3210-9876-abcdef123456"),
            },
            new EmployeeSkill
            {
                EmployeeId = Guid.Parse("3f5c2297-1f2b-4d5e-8a7f-9b3e24e31a45"),
                SkillId = Guid.Parse("2b3c4d5e-6f7a-8901-bcde-234567abcdef"),
            },
            new EmployeeSkill
            {
                EmployeeId = Guid.Parse("4d6a8b2c-7e3f-47f9-a2b5-6c9f3f123456"),
                SkillId = Guid.Parse("1a2b3c4d-5e6f-7890-abcd-123456abcdef"),
            },
            new EmployeeSkill
            {
                EmployeeId = Guid.Parse("7e1a2b3c-4f5d-6789-abcd-1234567890ef"),
                SkillId = Guid.Parse("2b3c4d5e-6f7a-8901-bcde-234567abcdef"),
            },
            new EmployeeSkill
            {
                EmployeeId = Guid.Parse("3f5c2297-1f2b-4d5e-8a7f-9b3e24e31a45"),
                SkillId = Guid.Parse("3c4d5e6f-7a8b-9012-cdef-345678abcdef"),
            });
    }
}