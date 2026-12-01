using ErrorOr;

namespace Library.Domain.Users;

public sealed class User
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private User()
    {
    }

    public static ErrorOr<User> Create(string name, string email, string passwordHash, UserRole role, DateTime now)
    {
        return new User
        {
            Id = Guid.CreateVersion7(),
            Name = name,
            Email = email.ToLowerInvariant(),
            PasswordHash = passwordHash,
            Role = role,
            CreatedAt = now,
        };
    }
}
