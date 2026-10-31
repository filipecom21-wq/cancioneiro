namespace Cancioneiro.Domain;

public class EntidadeNaoEncontradaException : DomainException
{
    public EntidadeNaoEncontradaException(string message) : base(message)
    {
    }
}