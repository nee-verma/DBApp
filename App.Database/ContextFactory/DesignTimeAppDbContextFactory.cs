using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using App.Database.Schema.Dbo;

namespace App.Database.ContextFactory
{
    public class DesignTimeAppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            Console.WriteLine($"IDesignTimeDbContextFactory.CreateDbContext for --> AppDbContext");
            var environmentName = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

            var basePath = Directory.GetCurrentDirectory();
            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json")
                .AddJsonFile($"appsettings.{environmentName}.json", optional: true)
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Could not find connection string named 'DefaultConnection'");
            }
            Console.WriteLine($"Database Connection: {connectionString}");

            var builder = new DbContextOptionsBuilder<AppDbContext>();
            builder.UseSqlServer(connectionString, x => x.MigrationsHistoryTable("__SchemaMigrations", "dbo"));
            builder.EnableSensitiveDataLogging();
            builder.EnableDetailedErrors();

            return new AppDbContext(builder.Options);
        }
    }
}
