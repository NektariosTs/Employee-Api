using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmployeesApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "employeesApi");

            migrationBuilder.CreateTable(
                name: "Employees",
                schema: "employeesApi",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    First_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Last_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Position = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Department = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Skills",
                schema: "employeesApi",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skills", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeSkill",
                schema: "employeesApi",
                columns: table => new
                {
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SkillId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeSkill", x => new { x.EmployeeId, x.SkillId });
                    table.ForeignKey(
                        name: "FK_EmployeeSkill_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "employeesApi",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeSkill_Skills_SkillId",
                        column: x => x.SkillId,
                        principalSchema: "employeesApi",
                        principalTable: "Skills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "employeesApi",
                table: "Employees",
                columns: new[] { "Id", "Department", "Email", "First_name", "Last_name", "Position", "Salary" },
                values: new object[,]
                {
                    { new Guid("3f5c2297-1f2b-4d5e-8a7f-9b3e24e31a45"), "IT", "nektarios@gmail.com", "nektarios", "Tsagkaris", "junior developer", 5000m },
                    { new Guid("4d6a8b2c-7e3f-47f9-a2b5-6c9f3f123456"), "IT", "kostas@gmail.com", "kostas", "kostakis", "mid developer", 10000m },
                    { new Guid("7e1a2b3c-4f5d-6789-abcd-1234567890ef"), "IT", "gianis@gmail.com", "giannis", "gianakis", "senior developer", 15000m }
                });

            migrationBuilder.InsertData(
                schema: "employeesApi",
                table: "Skills",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("1a2b3c4d-5e6f-7890-abcd-123456abcdef"), "Backend development", "Java" },
                    { new Guid("2b3c4d5e-6f7a-8901-bcde-234567abcdef"), "Frontend development", "Angular" },
                    { new Guid("3c4d5e6f-7a8b-9012-cdef-345678abcdef"), "Frontend development", "React" },
                    { new Guid("9a8b7c6d-5e4f-3210-9876-abcdef123456"), "Backend development", "C#" }
                });

            migrationBuilder.InsertData(
                schema: "employeesApi",
                table: "EmployeeSkill",
                columns: new[] { "EmployeeId", "SkillId" },
                values: new object[,]
                {
                    { new Guid("3f5c2297-1f2b-4d5e-8a7f-9b3e24e31a45"), new Guid("2b3c4d5e-6f7a-8901-bcde-234567abcdef") },
                    { new Guid("3f5c2297-1f2b-4d5e-8a7f-9b3e24e31a45"), new Guid("3c4d5e6f-7a8b-9012-cdef-345678abcdef") },
                    { new Guid("3f5c2297-1f2b-4d5e-8a7f-9b3e24e31a45"), new Guid("9a8b7c6d-5e4f-3210-9876-abcdef123456") },
                    { new Guid("4d6a8b2c-7e3f-47f9-a2b5-6c9f3f123456"), new Guid("1a2b3c4d-5e6f-7890-abcd-123456abcdef") },
                    { new Guid("7e1a2b3c-4f5d-6789-abcd-1234567890ef"), new Guid("2b3c4d5e-6f7a-8901-bcde-234567abcdef") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeSkill_SkillId",
                schema: "employeesApi",
                table: "EmployeeSkill",
                column: "SkillId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeSkill",
                schema: "employeesApi");

            migrationBuilder.DropTable(
                name: "Employees",
                schema: "employeesApi");

            migrationBuilder.DropTable(
                name: "Skills",
                schema: "employeesApi");
        }
    }
}
