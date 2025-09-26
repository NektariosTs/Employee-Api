using System.Reflection;
using EmployeesApi.Endpoints;
using EmployeesApi.Extensions;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.AddApplicationServices();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo{ Title = "EmployeesApi", Version = "v1",Description="EmployeesApi with .net" });
    
    //set the comments path for swagger JSON and UI.
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
var app = builder.Build();

//Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Employees API V1");
    });
}

app.UseCors();

app.UseHttpsRedirection();
app.UseExceptionHandler();

app.MapGroup("/api/v1")
    .WithTags("EmployeesApi endpoints")
    .MapEmployeeEndpoint();

app.MapGroup("/api/v1")
    .WithTags("Skills endpoints")
    .MapSkillsEndpoints();
    


app.Run();

