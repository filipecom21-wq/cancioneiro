using Cancioneiro.Infrastructure.Security;
using Xunit;

namespace Cancioneiro.Tests.Infrastructure.Security;

public class SenhaHasherTests
{
    [Fact]
    public void DeveVerificarSenhaCorreta()
    {
        // Arrange
        var hasher = new SenhaHasher();
        var senha = "Senha123";

        var hash = hasher.GerarHash(senha);

        // Act
        var resultado = hasher.VerificarSenha(senha, hash);

        // Assert
        Assert.True(resultado);
    }

    [Fact]
    public void DeveRejeitarSenhaIncorreta()
    {
        // Arrange
        var hasher = new SenhaHasher();
        var senha = "Senha123";
        var senhaIncorreta = "SenhaIncorreta";

        var hash = hasher.GerarHash(senha);
        
        // Act
        var resultado = hasher.VerificarSenha(senhaIncorreta, hash);

        // Assert
        Assert.False(resultado);
    }

    [Fact]
    public void DeveGerarHashesDiferentesParaMesmaSenha()
    {
        // Arrange
        var hasher = new SenhaHasher();
        var senha = "Senha123";

        // Act
        var hash1 = hasher.GerarHash(senha);
        var hash2 = hasher.GerarHash(senha);

        // Assert
        Assert.NotEqual(hash1, hash2);
    }

    [Fact]
    public void NaoDeveRetornarSenhaOriginalComoHash()
    {
        // Arrange
        var hasher = new SenhaHasher();
        var senha = "Senha123";
        var hash = hasher.GerarHash(senha);

        // Act & Assert
        Assert.NotEqual(senha, hash);
    
    }
}