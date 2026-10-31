namespace Cancioneiro.Domain

{
public interface IComposicaoRepository
{
    Task<List<Composicao>> ListarComposicoesPorUsuarioIdAsync(int usuarioId);
    Task<Composicao?> ObterComposicaoPorIdAsync(int id);
    void AdicionarComposicao(Composicao composicao);
    void AtualizarComposicao(Composicao composicao);
    Task<bool> ExcluirComposicaoAsync(int id);
}
}