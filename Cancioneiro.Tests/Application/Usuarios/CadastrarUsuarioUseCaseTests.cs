using Cancioneiro.Domain;
using Cancioneiro.Application.Interfaces;
using Cancioneiro.Application.DTOs.Usuarios;
using Cancioneiro.Application.UseCases.Usuarios;
using Moq;
using Xunit;

namespace Cancioneiro.Tests.Application.Usuarios;

public class CadastrarUsuarioUseCaseTests
{
    [Fact]
    public async Task DeveCadastrarUsuarioComSucesso()
    {
        // Arrange
        var usuarioRepositoryMock = new Mock<IUsuarioRepository>();
        var unitOfWorkMock = new Mock<IUnitOfWork>();
        var senhaHasherMock = new Mock<ISenhaHasher>();

        usuarioRepositoryMock
            .Setup(r => r.ObterUsuarioPorEmailAsync("teste@exemplo.com"))
            .ReturnsAsync((Usuario?)null);

        unitOfWorkMock
            .SetupGet(u => u.UsuarioRepository)
            .Returns(usuarioRepositoryMock.Object);

        senhaHasherMock
            .Setup(h => h.GerarHash("senha123"))
            .Returns("HashSimulado");

        unitOfWorkMock
            .Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);
        
        var useCase = new CadastrarUsuarioUseCase(
            unitOfWorkMock.Object,
            senhaHasherMock.Object
        );

        var request = new CadastrarUsuarioRequest(
            "Usuario Teste",
            "teste@exemplo.com",
            "senha123"
        );

        // Act
        var response = await useCase.ExecutarAsync(request);

        // Assert
        Assert.Equal(request.Nome, response.Nome);
        Assert.Equal(request.Email, response.Email);

        usuarioRepositoryMock.Verify(
            r => r.AdicionarUsuario(
                It.Is<Usuario>(u =>
                    u.SenhaHash == "HashSimulado"
                )
            ), Times.Once()
        );

        senhaHasherMock.Verify(
            h => h.GerarHash(request.Senha),
            Times.Once()

        );

        unitOfWorkMock.Verify(
            u => u.SaveChangesAsync(),
            Times.Once()
        );

    }

    [Fact]

    public async Task DeveImpedirCadastroDeUsuarioDuplicado()
    {
        // Arrange
        var usuarioRepositoryMock = new Mock<IUsuarioRepository>();
        var unitOfWorkMock = new Mock<IUnitOfWork>();
        var senhaHasherMock = new Mock<ISenhaHasher>();

        usuarioRepositoryMock
            .Setup(r => r.ObterUsuarioPorEmailAsync("teste@exemplo.com"))
            .ReturnsAsync(new Usuario(
                "Usuario Existente", 
                "teste@exemplo.com", 
                "HashExistente"
                ));

        unitOfWorkMock
            .SetupGet(u => u.UsuarioRepository)
            .Returns(usuarioRepositoryMock.Object);

        var useCase = new CadastrarUsuarioUseCase(
            unitOfWorkMock.Object,
            senhaHasherMock.Object
        );

        var request = new CadastrarUsuarioRequest(
            "Usuario Teste",
            "teste@exemplo.com",
            "senha123"
        );

        // Act & Assert
        var exception = await Assert.ThrowsAsync<DomainException>(
            () => useCase.ExecutarAsync(request)
        );

        Assert.Equal(
            "Já existe um usuário cadastrado com este email.", 
            exception.Message
        );


        senhaHasherMock.Verify(
            h => h.GerarHash(It.IsAny<string>()),
            Times.Never()
        );

        usuarioRepositoryMock.Verify(
            r => r.AdicionarUsuario(It.IsAny<Usuario>()),
            Times.Never()
        );

        unitOfWorkMock.Verify(
            u => u.SaveChangesAsync(),
            Times.Never()
        );
    }

    [Fact]
    public async Task DeveImpedirCadastroComSenhaVazia()
    {
        // Arrange
        var usuarioRepositoryMock = new Mock<IUsuarioRepository>();
        var unitOfWorkMock = new Mock<IUnitOfWork>();
        var senhaHasherMock = new Mock<ISenhaHasher>();

        
        unitOfWorkMock
            .SetupGet(u => u.UsuarioRepository)
            .Returns(usuarioRepositoryMock.Object);

        var useCase = new CadastrarUsuarioUseCase(
            unitOfWorkMock.Object,
            senhaHasherMock.Object
        );

        var request = new CadastrarUsuarioRequest(
            "Usuario Novo",
            "teste@exemplo.com",
            ""
        );
        
        // Act & Assert
        var exception = await Assert.ThrowsAsync<DomainException>(
            () => useCase.ExecutarAsync(request)
        );

        Assert.Equal(
            "A senha do usuário não pode ser vazia.",
            exception.Message
        );

        usuarioRepositoryMock.Verify(
            r => r.ObterUsuarioPorEmailAsync(It.IsAny<String>()),
            Times.Never()
        );

        senhaHasherMock.Verify(
            h => h.GerarHash(It.IsAny<string>()),
            Times.Never()
        );

        usuarioRepositoryMock.Verify(
            r => r.AdicionarUsuario(It.IsAny<Usuario>()),
            Times.Never()
        );

        unitOfWorkMock.Verify(
            u => u.SaveChangesAsync(),
            Times.Never()
        );
    }
}