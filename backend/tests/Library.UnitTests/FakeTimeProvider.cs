namespace Library.UnitTests;

// A clock that always returns the same time, so tests never depend on the real date.
public sealed class FakeTimeProvider(DateTime utcNow) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => new(utcNow);
}
