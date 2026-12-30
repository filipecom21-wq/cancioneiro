namespace Cancioneiro.Application.DTOs.Usuarios
{
    public record AutenticarUsuarioResponse(
        int Id,
        string Nome,
        string Email
    );
}