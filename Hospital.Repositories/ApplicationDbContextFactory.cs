using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace Hospital.Repositories
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            // Adjust this path to where your appsettings.json is (e.g., Hospital.Web)
            var basePath = Directory.GetParent(Directory.GetCurrentDirectory())?.FullName;

            var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("HospitalManagementSystem/appsettings.json")  // Use relative path from solution root
            .Build();

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
