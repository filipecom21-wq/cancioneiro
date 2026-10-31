using Cancioneiro.Domain;

namespace Cancioneiro.Tests;

public class UsuarioTests
{
    [Fact]
    public void CriarUsuario_ComNomeEmailESenhaValidos_DeveCriarUsuario()
    {
        // Arrange & Act
        var usuario = new Usuario(
            "Filipe",
            "filipe@exemplo.com",
            "hash-ficticio");

        // Assert
        Assert.Equal("Filipe", usuario.Nome);
        Assert.Equal("filipe@exemplo.com", usuario.Email);
        Assert.Equal("hash-ficticio", usuario.SenhaHash);
    }

    [Fact]
    public void CriarUsuario_ComNomeVazio_DeveLancarDomainException()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => new Usuario(
            "",
            "filipe@exemplo.com",
            "hash-ficticio"));
        Assert.Equal("O nome do usuário não pode ser vazio.", exception.Message);
    }

    [Fact]
    public void CriarUsuario_ComEmailVazio_DeveLancarDomainException()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => new Usuario(
            "Filipe",
            "",
            "hash-ficticio"));
        Assert.Equal("O email do usuário não pode ser vazio.", exception.Message);
    }

    [Fact]
    public void CriarUsuario_ComEmailInvalido_DeveLancarDomainException()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => new Usuario(
            "Filipe",
            "filipe@exemplo",
            "hash-ficticio"));
        Assert.Equal("O formato do email do usuário não é válido.", exception.Message);
    }

    [Fact]
    public void CriarUsuario_ComSenhaVazia_DeveLancarDomainException()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => new Usuario(
            "Filipe",
            "filipe@exemplo.com",
            ""));
        Assert.Equal("A senha do usuário não pode ser vazia.", exception.Message);
    }

    [Fact]
    public void CriarUsuario_ComSenhaApenasComEspacos_DeveLancarDomainException()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => new Usuario(
            "Filipe",
            "filipe@exemplo.com",
            "   "));
        Assert.Equal("A senha do usuário não pode ser vazia.", exception.Message);
    }

    [Fact]
    public void CriarUsuario_ComEmailSemArroba_DeveLancarDomainException()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => new Usuario(
            "Filipe",
            "filipeexemplo.com",
            "hash-ficticio"));
        Assert.Equal("O formato do email do usuário não é válido.", exception.Message);
    }

    [Fact]
    public void CriarUsuario_ComArrobaNoFinal_DoitLancarDomainException()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => new Usuario(
            "Filipe",
            "filipe@",
            "hash-ficticio"));
        Assert.Equal("O formato do email do usuário não é válido.", exception.Message);
    }

    [Fact]
    public void CriarUsuario_ComNomeApenasComEspacos_DeveLancarDomainException()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => new Usuario(
            "   ",
            "filipe@exemplo.com",
            "hash-ficticio"));
        Assert.Equal("O nome do usuário não pode ser vazio.", exception.Message);
    }

    [Fact]
    public void CriarUsuario_ComEmailApenasComEspacos_DeveLancarDomainException()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => new Usuario(
            "Filipe",
            "   ",
            "hash-ficticio"));
        Assert.Equal("O email do usuário não pode ser vazio.", exception.Message);
    }

    [Fact]
    public void CriarUsuario_ComNomeNulo_DeveLancarDomainException()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => new Usuario(
            null!,
            "filipe@exemplo.com",
            "hash-ficticio"));
        Assert.Equal("O nome do usuário não pode ser vazio.", exception.Message);
    }

    [Fact]
    public void CriarUsuario_ComEmailNulo_DeveLancarDomainException()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => new Usuario(
            "Filipe",
            null!,
            "hash-ficticio"));
        Assert.Equal("O email do usuário não pode ser vazio.", exception.Message);
    }

    [Fact]
    public void CriarUsuario_ComSenhaHashNula_DeveLancarDomainException()
    {
        var exception = Assert.Throws<DomainException>(() =>
            new Usuario(
                "Filipe",
                "filipe@exemplo.com",
                null!));

        Assert.Equal("A senha do usuário não pode ser vazia.", exception.Message);
    }

    [Fact]
    public void CriarUsuario_ComEmailComEspacosNasExtremidades_DeveLancarDomainException()
    {
       var exception = Assert.Throws<DomainException>(() =>
            new Usuario(
                "Filipe",
                " filipe@exemplo.com ",
                "hash-ficticio"));

        Assert.Equal("O formato do email do usuário não é válido.", exception.Message);
    }
}
