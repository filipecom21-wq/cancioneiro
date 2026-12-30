namespace Cancioneiro.Application.DTOs.Usuarios
{
    public record AutenticarUsuarioRequest(
        string Email,
        string Senha
    );
}