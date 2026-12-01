using ErrorOr;

namespace Library.Domain.Users;

public static class UserErrors
{
    public static readonly Error NameRequired = Error.Validation("name", "Name is required.");

    public static readonly Error NameTooLong =
        Error.Validation("name", $"Name must have at most {User.NameMaxLength} characters.");

    public static readonly Error InvalidEmail = Error.Validation("email", "Email is not valid.");

    public static readonly Error EmailTooLong =
        Error.Validation("email", $"Email must have at most {User.EmailMaxLength} characters.");

    public static readonly Error EmailAlreadyInUse = Error.Conflict(description: "This email is already in use.");
}
