namespace Cancioneiro.Domain

{
    public class Composicao

{
    public int Id { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string Letra { get; private set; } = string.Empty;
    public DateTime DataCriacao { get; private set; } = DateTime.UtcNow;
    public int UsuarioId { get; private set; }
    public Usuario? Usuario { get; private set; }

    private Composicao() { }

    public Composicao(string titulo, string letra, Usuario usuario)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new DomainException("O título da composição não pode ser vazio.");
        if (usuario is null)
            throw new DomainException("A composição deve estar associada a um usuário.");
        if (letra is null)
            throw new DomainException("A letra da composição não pode ser nula.");

        Titulo = titulo;
        Letra = letra;
        Usuario = usuario;
    }
}

}
