
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using DataModules.Data;

string configDir = Path.GetFullPath(
    Path.Combine(AppContext.BaseDirectory, @"D:\Repos2\StudentsGradeHelper\DataModules"));

IConfiguration configuration = new ConfigurationBuilder()
    .SetBasePath(configDir)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

string? connectionString = configuration.GetConnectionString("DefaultConnection");

// Check that connection string was found successfully
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.WriteLine("Connection string 'DefaultConnection' was not found.");
    return;
}

/// Build DbContextOptions manually for AppDbContext
var options = new DbContextOptionsBuilder<DataContext>().UseSqlite(connectionString) // Tell EF Core to use SQL Server with this connection string
    .Options;

// Create DbContext instance manually using the configured options
using var context = new DataContext(options);

// Test
Console.WriteLine("================================================");

Console.WriteLine(context.Database.CanConnect()
    ? "Connected! You are ready to retrieve Data :-)"
    : "Failed to connect.");

Console.WriteLine("================================================");