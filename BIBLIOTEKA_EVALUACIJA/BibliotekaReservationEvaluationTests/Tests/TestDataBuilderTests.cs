using BibliotekaReservationEvaluationTests.TestData;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Models;

[TestFixture]
public class TestDataBuilderTests
{
    [Test]
    public async Task TestDataBuilder_CreatesAndSavesEntities()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        using var scope = factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<BibliotekaContext>();

        var builder = new TestDataBuilder(context);

        var clan = await builder.CreateClanAsync();
        var knjiga = await builder.CreateKnjigaAsync();
        var primerak = await builder.CreatePrimerakAsync(knjiga);

        var sacuvanClan = await context.Clanovi
            .AsNoTracking()
            .SingleOrDefaultAsync(c => c.Id == clan.Id);

        var sacuvanaKnjiga = await context.Knjige
            .AsNoTracking()
            .SingleOrDefaultAsync(k => k.ID == knjiga.ID);

        var sacuvanPrimerak = await context.Primerci
            .AsNoTracking()
            .Include(p => p.Knjiga)
            .SingleOrDefaultAsync(p => p.ID == primerak.ID);

        Assert.That(sacuvanClan, Is.Not.Null);
        Assert.That(sacuvanClan!.BrojClanskeKarte,
            Is.EqualTo(clan.BrojClanskeKarte));
        Assert.That(sacuvanClan.Telefon,
            Is.EqualTo(clan.Telefon));

        Assert.That(sacuvanaKnjiga, Is.Not.Null);
        Assert.That(sacuvanaKnjiga!.ISBN,
            Is.EqualTo(knjiga.ISBN));

        Assert.That(sacuvanPrimerak, Is.Not.Null);
        Assert.That(sacuvanPrimerak!.InventarskiBroj,
            Is.EqualTo(primerak.InventarskiBroj));
        Assert.That(sacuvanPrimerak.Status,
            Is.EqualTo((int)StatusPrimerka.Dostupno));


        Assert.That(sacuvanPrimerak.Knjiga, Is.Not.Null);
        Assert.That(sacuvanPrimerak.Knjiga!.ID,
            Is.EqualTo(knjiga.ID));
    }
}