using Library.Domain.Users;

namespace Library.Application.Auth;

public sealed record UserResponse(Guid Id, string Name, string Email, string Role)
{
    public static UserResponse From(User user) => new(user.Id, user.Name, user.Email, user.Role.ToString());
}
