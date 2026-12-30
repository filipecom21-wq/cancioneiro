using Cancioneiro.Domain;
using Cancioneiro.Application.DTOs.Usuarios;
using Cancioneiro.Application.Interfaces;

namespace Cancioneiro.Application.UseCases.Usuarios;

public class AutenticarUsuarioUseCase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISenhaHasher _senhaHasher;

    public AutenticarUsuarioUseCase(
        IUnitOfWork unitOfWork,
        ISenhaHasher senhaHasher
    )
    {
        _unitOfWork = unitOfWork;
        _senhaHasher = senhaHasher;
    }

    public async Task<AutenticarUsuarioResponse> ExecutarAsync(AutenticarUsuarioRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Senha))
            throw new DomainException("Insira uma senha.");
        if (string.IsNullOrWhiteSpace(request.Email))
            throw new DomainException("Insira um email.");

        Usuario? usuario = await _unitOfWork.UsuarioRepository.ObterUsuarioPorEmailAsync(request.Email);

        if (usuario == null)
            throw new DomainException("Usuário ou senha inválidos.");
        
        bool verify = _senhaHasher.VerificarSenha(request.Senha, usuario.SenhaHash);

        if (verify == false)
            throw new DomainException("Usuário ou senha inválidos.");

        return new AutenticarUsuarioResponse(
            usuario.Id,
            usuario.Nome,
            usuario.Email
        );
    }

}