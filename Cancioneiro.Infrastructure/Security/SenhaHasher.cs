using Cancioneiro.Application.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Cancioneiro.Infrastructure.Security;

public class SenhaHasher : ISenhaHasher
{
    private readonly PasswordHasher<object> _hasher = new();
    private readonly object _contexto = new();

    public string GerarHash(string senha)
    {
        return _hasher.HashPassword(_contexto, senha);
    }

    public bool VerificarSenha(string senha, string senhaHash)
    {
        var resultado = _hasher.VerifyHashedPassword(
            _contexto,
            senhaHash,
            senha
        );

        return resultado != PasswordVerificationResult.Failed;
    }
}