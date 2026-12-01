namespace Library.Application.Auth;

public interface IPasswordHasher
{
    string Hash(string password);
}
