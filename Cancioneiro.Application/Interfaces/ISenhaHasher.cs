namespace Cancioneiro.Application.Interfaces
{
    public interface ISenhaHasher
    {
        string GerarHash(string senha);
        bool VerificarSenha(string senha, string senhaHash);
    }
}