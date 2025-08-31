using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using CourseManagementSystem.Models;

namespace CourseManagementSystem.Data
{
    public class CseDeptContext : DbContext
    {
        public DbSet<Faculty> Faculties { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<StudentCourse> StudentCourses { get; set; } = null!;
        public DbSet<LogIn> LogIns { get; set; } = null!; // DbSet 名稱為 LogIns（複數），但映射到 LogIn 表
        public DbSet<UserCredentials> UserCredentials { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                try
                {
                    var configuration = new ConfigurationBuilder()
                        .SetBasePath(Directory.GetCurrentDirectory())
                        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                        .Build();

                    var connectionString = configuration.GetConnectionString("DefaultConnection");
                    if (string.IsNullOrEmpty(connectionString))
                    {
                        throw new InvalidOperationException("Connection string 'DefaultConnection' not found in appsettings.json.");
                    }
                    optionsBuilder.UseSqlServer(connectionString);
                }
                catch (FileNotFoundException ex)
                {
                    throw new FileNotFoundException("The configuration file 'appsettings.json' was not found. Please ensure it exists and is set to copy to the output directory.", ex);
                }
                catch (Exception ex)
                {
                    throw new Exception($"Failed to configure DbContext: {ex.Message}", ex);
                }
            }
        }
    }
}