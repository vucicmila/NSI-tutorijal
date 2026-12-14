using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace Models
{
    public class BibliotekaContextFactory : IDesignTimeDbContextFactory<BibliotekaContext>
    {
        public BibliotekaContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<BibliotekaContext>();
            var connectionString = configuration.GetConnectionString("BibliotekaCS");

            optionsBuilder.UseSqlServer(connectionString);

            return new BibliotekaContext(optionsBuilder.Options);
        }
    }
}
