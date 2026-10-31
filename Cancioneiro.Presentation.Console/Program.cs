
using Cancioneiro.Domain;
using Cancioneiro.Infrastructure.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cancioneiro.Presentation.Console;

public class Program
{
    public static void Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json",
                optional: false,
                reloadOnChange: true)
            .AddUserSecrets<Program>()
            .Build();

        var services = new ServiceCollection();

        services.AddInfrastructureServices(configuration);

        using var serviceProvider = services.BuildServiceProvider();
        using var scope = serviceProvider.CreateScope();

        // Valida a resolução das dependências.
        _ = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        System.Console.WriteLine("Cancioneiro iniciado com sucesso!");
    }
}

