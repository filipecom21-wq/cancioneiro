using Cancioneiro.Domain;

namespace Cancioneiro.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly CancioneiroDbContext _context;

    public UnitOfWork(CancioneiroDbContext context, IUsuarioRepository usuarioRepository, IComposicaoRepository composicaoRepository)
    {
        _context = context;
        UsuarioRepository = usuarioRepository;
        ComposicaoRepository = composicaoRepository;
    }

    public IUsuarioRepository UsuarioRepository { get; }
    public IComposicaoRepository ComposicaoRepository { get; }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}