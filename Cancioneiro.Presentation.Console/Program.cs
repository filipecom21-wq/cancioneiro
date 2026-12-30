
using Cancioneiro.Domain;
using Cancioneiro.Infrastructure.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Cancioneiro.Application;
using Cancioneiro.Application.DTOs.Usuarios;
using Cancioneiro.Application.UseCases.Usuarios;


namespace Cancioneiro.Presentation.Console;

public class Program
{
    public static async Task Main(string[] args)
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
        services.AddApplicationServices();

        using var serviceProvider = services.BuildServiceProvider();
        using var scope = serviceProvider.CreateScope();

        // Valida a resolução das dependências.
        var cadastrarUsuario = scope.ServiceProvider
        .GetRequiredService<CadastrarUsuarioUseCase>();

        var request = new CadastrarUsuarioRequest(
            "Usuario Teste",
            "teste@exemplo.com",
            "Cancioneiro@123"
        );

        var response = await cadastrarUsuario.ExecutarAsync(request);

        System.Console.WriteLine($"ID: {response.Id}");
        System.Console.WriteLine($"Nome: {response.Nome}");
        System.Console.WriteLine($"Email: {response.Email}");

        System.Console.WriteLine("Cancioneiro iniciado com sucesso!");
    }
}

