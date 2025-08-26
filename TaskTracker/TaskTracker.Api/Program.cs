using Microsoft.EntityFrameworkCore;
using TaskTracker.Core.Interfaces;
using TaskTracker.Infrastructure.Repositories;
using TaskTracker.Infrastructure.Data; // Add this

var builder = WebApplication.CreateBuilder(args);

// ===== Service Registration (Dependency Injection) =====
builder.Services.AddControllers();

// Add DbContext with MySQL configuration
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 0))
    ));

// Register repository
builder.Services.AddScoped<ITaskRepository, EfTaskRepository>();

// ===== Swagger / OpenAPI Setup =====
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ===== Middleware Pipeline =====
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "TaskTracker API v1");
    c.RoutePrefix = string.Empty;
});

app.MapControllers();
app.Run();