
using Microsoft.EntityFrameworkCore.Storage;

public class TestDatabaseFixture
{
    public string DatabaseName { get; } =
        $"ReservationEvaluation_{Guid.NewGuid()}";

    public InMemoryDatabaseRoot DatabaseRoot { get; } = new();
}
