using Microsoft.Extensions.Time.Testing;

public class FakeTimeProviderFixture
{
    public FakeTimeProvider TimeProvider { get; }

    public FakeTimeProviderFixture()
    {
        var initialTime = new DateTimeOffset(
            2026, 12, 4, 10, 0, 0,
            TimeZoneInfo.Local.GetUtcOffset(
                new DateTime(2026, 12, 4, 10, 0, 0)
            )
        );

        TimeProvider = new FakeTimeProvider(initialTime);
    }

    public DateTime Now => TimeProvider.GetLocalNow().DateTime;

    public void Advance(TimeSpan duration)
    {
        TimeProvider.Advance(duration);
    }

    public void SetTime(DateTime dateTime)
    {
        var offset = TimeZoneInfo.Local.GetUtcOffset(dateTime);
        TimeProvider.SetUtcNow(new DateTimeOffset(dateTime, offset));
    }
}