using System.ComponentModel.DataAnnotations;

namespace Cancioneiro.Domain;

public class Usuario
{
    public int Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string SenhaHash { get; private set; } = string.Empty;

    public Usuario(string nome, string email, string senhaHash)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("O nome do usuário não pode ser vazio.");
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("O email do usuário não pode ser vazio.");
        if (string.IsNullOrWhiteSpace(senhaHash))
            throw new DomainException("A senha do usuário não pode ser vazia.");
        var emailAttribute = new EmailAddressAttribute();
        var partesEmail = email.Split('@');
        if (email != email.Trim() ||
        !emailAttribute.IsValid(email) ||
        partesEmail.Length != 2 ||
        !partesEmail[1].Contains('.') ||
        partesEmail[1].StartsWith('.') ||
        partesEmail[1].EndsWith('.'))
            throw new DomainException("O formato do email do usuário não é válido.");

        Nome = nome;
        Email = email;
        SenhaHash = senhaHash;
    }
}
