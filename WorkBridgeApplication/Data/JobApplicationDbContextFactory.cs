using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace WorkBridgeApplication.Data
{
    public class JobApplicationDbContextFactory : IDesignTimeDbContextFactory<JobApplicationDbContext>
    {
        public JobApplicationDbContext CreateDbContext(string[] args)
        {
            // Load configuration (appsettings.json)
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<JobApplicationDbContext>();

            // Use the real SQL Server connection string from appsettings.json
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            optionsBuilder.UseSqlServer(connectionString);

            return new JobApplicationDbContext(optionsBuilder.Options);
        }
    }
}
