using Cancioneiro.Domain;

namespace Cancioneiro.Tests;

public class ComposicaoTests
{
    [Fact]
    public void CriarComposicao_ComTituloValidoELetraVazia_DeveCriarComposicao()
    {
        // Arrange
        var usuario = new Usuario(
            "Filipe",
            "filipe@exemplo.com",
            "hash-ficticio");

        // Act
        var composicao = new Composicao(
            "Giovana meu amor",
            "",
            usuario);

        // Assert
        Assert.Equal("Giovana meu amor", composicao.Titulo);
        Assert.Equal("", composicao.Letra);
        Assert.Same(usuario, composicao.Usuario);
    }

    [Fact]
    public void CriarComposicao_ComTituloVazio_DeveLancarDomainException()
    {
        // Arrange
        var usuario = new Usuario(
            "Filipe",
            "filipe@exemplo.com",
            "hash-ficticio");

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => new Composicao(
            "",
            "Giovana, eu te amo",
            usuario));

        Assert.Equal("O título da composição não pode ser vazio.", exception.Message);
    }

    [Fact]
    public void CriarComposicao_ComTituloApenasComEspacos_DeveLancarDomainException()
    {
        // Arrange
        var usuario = new Usuario(
            "Filipe",
            "filipe@exemplo.com",
            "hash-ficticio");

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => new Composicao(
            "   ",
            "Giovana, eu te amo",
            usuario));

        Assert.Equal("O título da composição não pode ser vazio.", exception.Message);
    }

    [Fact]
    public void CriarComposicao_ComUsuarioNulo_DeveLancarDomainException()
    {
        //Arrange
        Usuario? usuario = null;

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => new Composicao(
            "Giovana meu amor",
            "Giovana, eu te amo",
            usuario!));

        Assert.Equal("A composição deve estar associada a um usuário.", exception.Message);
    }

    [Fact]
    public void CriarComposicao_ComLetraNula_DeveLancarDomainException()
    {
        var usuario = new Usuario(
            "Filipe",
            "filipe@exemplo.com",
            "hash-ficticio");

        var exception = Assert.Throws<DomainException>(() =>
            new Composicao(
                "Minha canção",
                null!,
                usuario));

        Assert.Equal("A letra da composição não pode ser nula.", exception.Message);
    }
}
