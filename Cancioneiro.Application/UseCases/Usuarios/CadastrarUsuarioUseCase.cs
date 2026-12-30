using Cancioneiro.Domain;
using Cancioneiro.Application.Interfaces;
using Cancioneiro.Application.DTOs.Usuarios;

namespace Cancioneiro.Application.UseCases.Usuarios;

public class CadastrarUsuarioUseCase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISenhaHasher _senhaHasher;

    public CadastrarUsuarioUseCase(
        IUnitOfWork unitOfWork,
        ISenhaHasher senhaHasher)
    {
        _unitOfWork = unitOfWork;
        _senhaHasher = senhaHasher;
    }

    public async Task<CadastrarUsuarioResponse> ExecutarAsync(CadastrarUsuarioRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Senha))
            throw new DomainException("A senha do usuário não pode ser vazia.");

        if (await _unitOfWork.UsuarioRepository.ObterUsuarioPorEmailAsync(request.Email) != null)
            throw new DomainException("Já existe um usuário cadastrado com este email.");

        var usuario = new Usuario(
            request.Nome,
            request.Email,
            _senhaHasher.GerarHash(request.Senha)
        );

        _unitOfWork.UsuarioRepository.AdicionarUsuario(usuario);
        await _unitOfWork.SaveChangesAsync();

        return new CadastrarUsuarioResponse(
            usuario.Id,
            usuario.Nome,
            usuario.Email
        );
    }
}