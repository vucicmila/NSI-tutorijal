using BibliotekaReservationEvaluationTests.TestData;
using Microsoft.Extensions.DependencyInjection;
using Models;

[TestFixture]
public class TestDataBuilderUniquenessTests
{
    [Test]
    public async Task TestDataBuilder_GeneratesUniqueValues()
    {

        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        using var scope = factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<BibliotekaContext>();

        var builder = new TestDataBuilder(context);

        var clanovi = new List<Clan>();
        var knjige = new List<Knjiga>();
        var primerci = new List<Primerak>();


        for (int i = 0; i < 10; i++)
        {
            clanovi.Add(await builder.CreateClanAsync());

            var knjiga = await builder.CreateKnjigaAsync();
            knjige.Add(knjiga);

            primerci.Add(await builder.CreatePrimerakAsync(knjiga));
        }

        Assert.That(
            clanovi.Select(c => c.BrojClanskeKarte).Distinct().Count(),
            Is.EqualTo(10),
            "Brojevi clanskih karata moraju biti jedinstveni.");

        Assert.That(
            clanovi.Select(c => c.Telefon).Distinct().Count(),
            Is.EqualTo(10),
            "Telefoni moraju biti jedinstveni.");

        Assert.That(
            knjige.Select(k => k.ISBN).Distinct().Count(),
            Is.EqualTo(10),
            "ISBN vrednosti moraju biti jedinstvene.");

        Assert.That(
            primerci.Select(p => p.InventarskiBroj).Distinct().Count(),
            Is.EqualTo(10),
            "Inventarski brojevi moraju biti jedinstveni.");
    }
}