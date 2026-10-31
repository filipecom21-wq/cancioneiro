using Cancioneiro.Domain;
using Microsoft.EntityFrameworkCore;

namespace Cancioneiro.Infrastructure.Repository;
public class UsuarioRepository : IUsuarioRepository

{
    private readonly CancioneiroDbContext _context;

    public UsuarioRepository(CancioneiroDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> ObterUsuarioPorIdAsync(int id)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<Usuario?> ObterUsuarioPorEmailAsync(string email)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public void AdicionarUsuario(Usuario usuario)
    {
        _context.Usuarios
        .Add(usuario);
    }

    public void AtualizarUsuario(Usuario usuario)
    {
        _context.Usuarios
        .Update(usuario);
    }

    public async Task<bool> ExcluirUsuarioAsync(int id)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Id == id);

        if (usuario != null)
        {
            _context.Usuarios
                .Remove(usuario);
            return true;
        }
        return false;
    }
}
