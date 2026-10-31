namespace Cancioneiro.Domain
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ObterUsuarioPorIdAsync(int id);
        Task<Usuario?> ObterUsuarioPorEmailAsync(string email);
        void AdicionarUsuario(Usuario usuario);
        void AtualizarUsuario(Usuario usuario);
        Task<bool> ExcluirUsuarioAsync(int id);
    }
}