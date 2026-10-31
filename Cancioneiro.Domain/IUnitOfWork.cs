namespace Cancioneiro.Domain;

    public interface IUnitOfWork
{
        IUsuarioRepository UsuarioRepository { get; }
        IComposicaoRepository ComposicaoRepository { get; }
        Task<int> SaveChangesAsync();
}
