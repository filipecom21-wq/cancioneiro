namespace Cancioneiro.Application.DTOs.Usuarios
{
    public record CadastrarUsuarioRequest(
        string Nome,
        string Email,
        string Senha
    );
}