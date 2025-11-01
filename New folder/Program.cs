using Microsoft.EntityFrameworkCore;
using RepositoryLaptop.Models;
using RepositoryLaptop.Repository;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<ILaptop, RepositotyLaptop>();

builder.Services.AddDbContext<LapDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("Laptop")));
// Add services to the container.

builder.Services.AddControllers();
// ✅ Add Swagger services
builder.Services.AddEndpointsApiExplorer(); // Required for minimal API and Swagger
builder.Services.AddSwaggerGen();           // Generates Swagger UI

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // ✅ Enable Swagger middleware
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();