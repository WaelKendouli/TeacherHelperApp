using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using DataModules.Data;

namespace FileConvertionModule.Modules
{
    public class DbContextTools
    {
        public static DataContext OpenDbContetx()
        {
            string configDir = Path.GetFullPath(
    Path.Combine(AppContext.BaseDirectory, @"D:\Repos2\StudentsGradeHelper\DataModules"));

            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(configDir)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            string? connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new Exception("Connection string 'DefaultConnection' was not found.");
            }
            var options = new DbContextOptionsBuilder<DataContext>().UseSqlite(connectionString).Options;

            // Create DbContext instance manually using the configured options
             var context = new DataContext(options);
            return context;
        }

        public static void CloseDbContext(DataContext context)
        {
            context.Dispose();
        }
    }
}
