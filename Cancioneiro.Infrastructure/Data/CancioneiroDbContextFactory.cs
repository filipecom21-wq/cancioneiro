using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;



namespace Cancioneiro.Infrastructure.Data;

public class CancioneiroDbContextFactory : IDesignTimeDbContextFactory<CancioneiroDbContext>
{
    public CancioneiroDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .AddUserSecrets("69722c9f-4124-4c6d-a414-91e8ecf4b5e1")
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<CancioneiroDbContext>();
        optionsBuilder.UseNpgsql(configuration.GetConnectionString("CancioneiroDatabase"));

        return new CancioneiroDbContext(optionsBuilder.Options);
    }
}