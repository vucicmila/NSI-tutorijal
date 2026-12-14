
using BibliotekaReservationEvaluationTests.Infrastructure;
using BibliotekaReservationEvaluationTests.TestData;
using Microsoft.EntityFrameworkCore;
using Models;

namespace BibliotekaReservationEvaluationTests.Tests;

[TestFixture]
[NonParallelizable]
public class UiTestDataBuilderTests
{
    [Test]
    [Timeout(60000)]
    public async Task UiTestDataBuilder_Should_CreateAndSaveLibraryData()
    {
        // Povezivanje sa posebnom SQL Server bazom
        await using var context = SqlServerTestDatabase.CreateContext();

        var builder = new UiTestDataBuilder(context);

        var clan = await builder.CreateClanAsync();

        var knjiga = await builder.CreateKnjigaAsync(
            $"UI test knjiga {Guid.NewGuid():N}"
        );

        var dostupanPrimerak = await builder.CreatePrimerakAsync(
            knjiga,
            StatusPrimerka.Dostupno
        );

        var iznajmljenPrimerak = await builder.CreatePrimerakAsync(
            knjiga,
            StatusPrimerka.Iznajmljeno
        );

        var iznajmljivanje = await builder.CreateIznajmljivanjeAsync(
            clan,
            iznajmljenPrimerak
        );

        // provera podataka kroz novi DbContext
        await using var verificationContext =
            SqlServerTestDatabase.CreateContext();

        var sacuvanaKnjiga = await verificationContext.Knjige
            .Include(k => k.PrimerciKnjige)
            .SingleAsync(k => k.ISBN == knjiga.ISBN);

        var sacuvanClan = await verificationContext.Clanovi
            .SingleAsync(c => c.BrojClanskeKarte == clan.BrojClanskeKarte);

        var sacuvanoIznajmljivanje =
            await verificationContext.Iznajmljivanja
                .Include(i => i.Clan)
                .Include(i => i.Primerak)
                .SingleAsync(i => i.Id == iznajmljivanje.Id);

        Assert.Multiple(() =>
        {
            Assert.That(sacuvanaKnjiga, Is.Not.Null);
            Assert.That(sacuvanaKnjiga.PrimerciKnjige, Has.Count.EqualTo(2));

            Assert.That(
                sacuvanaKnjiga.PrimerciKnjige!
                    .Single(p => p.ID == dostupanPrimerak.ID).Status,
                Is.EqualTo((int)StatusPrimerka.Dostupno)
            );

            Assert.That(
                sacuvanaKnjiga.PrimerciKnjige!
                    .Single(p => p.ID == iznajmljenPrimerak.ID).Status,
                Is.EqualTo((int)StatusPrimerka.Iznajmljeno)
            );

            Assert.That(
                sacuvanClan.BrojClanskeKarte,
                Is.EqualTo(clan.BrojClanskeKarte)
            );

            Assert.That(
                sacuvanoIznajmljivanje.Clan!.Id,
                Is.EqualTo(clan.Id)
            );

            Assert.That(
                sacuvanoIznajmljivanje.Primerak!.ID,
                Is.EqualTo(iznajmljenPrimerak.ID)
            );

            Assert.That(
                sacuvanoIznajmljivanje.DatumVracanja,
                Is.Null
            );
        });
    }




}
