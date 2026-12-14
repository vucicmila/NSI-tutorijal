using BibliotekaReservationEvaluationTests.TestData;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Models;

[TestFixture]
public class TestDataBuilderLoanTests
{
    [Test]
    public async Task TestDataBuilder_CreatesOverdueUnreturnedLoan()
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

        // prekoraceno iznajmljivanje
        var iznajmljivanje = await builder.CreateIznajmljivanjeAsync(
            clan,
            primerak,
            datumIznajmljivanja: DateTime.Today.AddDays(-15),
            rokZaVracanje: DateTime.Today.AddDays(-3));

        var sacuvanoIznajmljivanje = await context.Iznajmljivanja
            .AsNoTracking()
            .SingleOrDefaultAsync(i => i.Id == iznajmljivanje.Id);

        var sacuvanPrimerak = await context.Primerci
            .AsNoTracking()
            .SingleOrDefaultAsync(p => p.ID == primerak.ID);

        Assert.That(sacuvanoIznajmljivanje, Is.Not.Null);
        Assert.That(sacuvanoIznajmljivanje!.DatumVracanja, Is.Null);
        Assert.That(
            sacuvanoIznajmljivanje.RokZaVracanje,
            Is.LessThan(DateTime.Today));

        Assert.That(sacuvanPrimerak, Is.Not.Null);
        Assert.That(
            sacuvanPrimerak!.Status,
            Is.EqualTo((int)StatusPrimerka.Iznajmljeno));
    }
}