using ErrorOr;

namespace Library.Domain.Users;

public static class UserErrors
{
    public static readonly Error NameRequired = Error.Validation("name", "Name is required.");

    public static readonly Error NameTooLong =
        Error.Validation("name", $"Name must have at most {User.NameMaxLength} characters.");
}
