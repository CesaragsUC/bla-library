using Library.Domain.Users;

namespace Library.Application.Auth;

public interface ITokenGenerator
{
    string Generate(User user, DateTime expiresAt);
}
