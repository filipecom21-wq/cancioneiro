using Cancioneiro.Domain;
using Microsoft.EntityFrameworkCore;

namespace Cancioneiro.Infrastructure.Repository;

public class ComposicaoRepository : IComposicaoRepository
{
    private readonly CancioneiroDbContext _context;

    public ComposicaoRepository(CancioneiroDbContext context)
    {
        _context = context;
    }

    public async Task<List<Composicao>> ListarComposicoesPorUsuarioIdAsync(int usuarioId)
    {
        return await _context.Composicoes
            .Where(c => c.UsuarioId == usuarioId)
            .ToListAsync();
    }

    public async Task<Composicao?> ObterComposicaoPorIdAsync(int id)
    {
        return await _context.Composicoes
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public void AdicionarComposicao(Composicao composicao)
    {
        _context.Composicoes.Add(composicao);
    }

    public void AtualizarComposicao(Composicao composicao)
    {
        _context.Composicoes.Update(composicao);
    }

    public async Task<bool> ExcluirComposicaoAsync(int id)
    {
        var composicao = await _context.Composicoes
            .FirstOrDefaultAsync(c => c.Id == id);

        if (composicao != null)
        {
            _context.Composicoes.Remove(composicao);
            return true;
        }
        return false;
    }
}