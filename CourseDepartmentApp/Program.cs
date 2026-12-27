using CourseDepartmentApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .AddEnvironmentVariables()
    .Build();

var connectionString = configuration.GetConnectionString("DefaultConnection");

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Information);

builder.Services.AddDbContext<LmsDbContext>(options =>
    options.UseSqlServer(connectionString)
        .EnableSensitiveDataLogging()); // only in development

using var host = builder.Build();

await using var scope = host.Services.CreateAsyncScope();

var context = scope.ServiceProvider.GetRequiredService<LmsDbContext>();

Console.WriteLine($"Courses: {await context.Courses.CountAsync()}");
Console.WriteLine($"Departments: {await context.Departments.CountAsync()}");
