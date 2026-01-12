using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace globalLink.DataAndContext
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptions<ApplicationDbContext>();
            var builder = new DbContextOptionsBuilder<ApplicationDbContext>();
            
            builder.UseSqlServer(configuration.GetConnectionString("defaultConnection"));

            return new ApplicationDbContext(builder.Options);
        }
    }
}

