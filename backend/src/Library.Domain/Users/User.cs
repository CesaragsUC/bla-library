using System.Net.Mail;
using ErrorOr;

namespace Library.Domain.Users;

public sealed class User
{
    public const int NameMaxLength = 100;
    public const int EmailMaxLength = 200;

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
        var errors = Validate(name, email);
        if (errors.Count > 0)
        {
            return errors;
        }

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

    private static List<Error> Validate(string name, string email)
    {
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(name))
        {
            errors.Add(UserErrors.NameRequired);
        }
        else if (name.Length > NameMaxLength)
        {
            errors.Add(UserErrors.NameTooLong);
        }

        if (email.Length > EmailMaxLength)
        {
            errors.Add(UserErrors.EmailTooLong);
        }
        else if (!IsValidEmail(email))
        {
            errors.Add(UserErrors.InvalidEmail);
        }

        return errors;
    }

    // MailAddress also accepts "Name <email>"; comparing the address with the input rejects that form.
    private static bool IsValidEmail(string email) =>
        MailAddress.TryCreate(email, out var address) && address.Address == email;
}
