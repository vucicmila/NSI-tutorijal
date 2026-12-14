
using Microsoft.EntityFrameworkCore;
using Models;

namespace BibliotekaReservationEvaluationTests.Infrastructure;

public static class SqlServerTestDatabase
{
    private const string ConnectionString =
        "Server=(localdb)\\BibliotekaDB;Database=Biblioteka_Evaluacija_UI_Dobar";

    public static BibliotekaContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<BibliotekaContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        return new BibliotekaContext(options);
    }
}
