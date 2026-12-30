namespace Cancioneiro.Application.DTOs.Usuarios
{
    public record CadastrarUsuarioResponse(
        int Id,
        string Nome,
        string Email
    );
}