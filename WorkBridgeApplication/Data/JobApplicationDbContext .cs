using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IO;
using WorkBridgeApplication.Models;

namespace WorkBridgeApplication.Data
{
    public class JobApplicationDbContext : DbContext
    {
        public JobApplicationDbContext(DbContextOptions<JobApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> User => Set<User>();
        public DbSet<Job> Job => Set<Job>();
        public DbSet<JobApplication> JobApplication => Set<JobApplication>();
        public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ✅ Static seed data (no DateTime.Now)
            modelBuilder.Entity<Job>().HasData(
                new Job
                {
                    Id = 1,
                    Title = "Software Developer",
                    Description = "Develop and maintain C#/.NET applications.",
                    Location = "Hyderabad",
                    Deadline = new DateTime(2025, 08, 31),
                    PostedAt = new DateTime(2025, 07, 25, 10, 0, 0),
                    Role = "Developer",
                    YearsOfExperience = 2
                },
                new Job
                {
                    Id = 2,
                    Title = "System Analyst",
                    Description = "Analyze and design IT systems for business needs.",
                    Location = "Bangalore",
                    Deadline = new DateTime(2025, 09, 15),
                    PostedAt = new DateTime(2025, 07, 25, 10, 0, 0),
                    Role = "Analyst",
                    YearsOfExperience = 3
                }
            );
        }

        // ✅ Ensures EF Core can always configure the DB even at design-time
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                IConfigurationRoot configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json")
                    .Build();

                var connectionString = configuration.GetConnectionString("DefaultConnection");
                optionsBuilder.UseSqlServer(connectionString);
            }
        }
    }
}
