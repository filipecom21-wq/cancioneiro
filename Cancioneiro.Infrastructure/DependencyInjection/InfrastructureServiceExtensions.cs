using Cancioneiro.Infrastructure.Repository;
using Cancioneiro.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Cancioneiro.Application.Interfaces;
using Cancioneiro.Infrastructure.Security;

namespace Cancioneiro.Infrastructure.DependencyInjection;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Configurar o DbContext com a string de conexão do appsettings.json
        var connectionString = configuration.GetConnectionString("CancioneiroDatabase");
        services.AddDbContext<CancioneiroDbContext>(options =>
            options.UseNpgsql(connectionString));

            services.AddScoped<IComposicaoRepository, ComposicaoRepository>();
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ISenhaHasher, SenhaHasher>();

        return services;
    }
}