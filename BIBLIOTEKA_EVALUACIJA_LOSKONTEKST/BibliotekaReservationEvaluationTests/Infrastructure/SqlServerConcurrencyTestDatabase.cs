
using Microsoft.EntityFrameworkCore;
using Models;

namespace BibliotekaReservationEvaluationTests.Infrastructure;

public static class SqlServerConcurrencyTestDatabase
{
    private const string ConnectionString =
        "Server=(localdb)\\BibliotekaDB;Database=Biblioteka_Evaluacija_INT_Los";

    public static BibliotekaContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<BibliotekaContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        return new BibliotekaContext(options);
    }
}
