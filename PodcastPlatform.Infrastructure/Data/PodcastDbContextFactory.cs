using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace PodcastPlatform.Infrastructure.Data
{
    public class PodcastDbContextFactory : IDesignTimeDbContextFactory<PodcastDbContext>
    {
        public PodcastDbContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../PodcastPlatform.WPF"))
                .AddJsonFile("appsettings.json")
                .AddUserSecrets<PodcastDbContextFactory>()
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<PodcastDbContext>();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            optionsBuilder.UseNpgsql(connectionString);

            return new PodcastDbContext(optionsBuilder.Options);
        }
    }
}