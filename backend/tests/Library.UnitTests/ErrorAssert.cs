using ErrorOr;

namespace Library.UnitTests;

public static class ErrorAssert
{
    public static void HasValidationError<T>(ErrorOr<T> result, string field)
    {
        Assert.True(result.IsError);
        Assert.Contains(result.Errors, error => error.Type == ErrorType.Validation && error.Code == field);
    }
}
