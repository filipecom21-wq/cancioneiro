using Microsoft.Extensions.DependencyInjection;
using Cancioneiro.Application.UseCases.Usuarios;

namespace Cancioneiro.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<CadastrarUsuarioUseCase>();
        services.AddScoped<AutenticarUsuarioUseCase>();

        return services;
    }
}