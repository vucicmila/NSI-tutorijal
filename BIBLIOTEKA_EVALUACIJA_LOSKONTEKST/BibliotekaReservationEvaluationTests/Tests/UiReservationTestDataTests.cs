
using BibliotekaReservationEvaluationTests.Infrastructure;
using BibliotekaReservationEvaluationTests.TestData;
using Microsoft.EntityFrameworkCore;
using Models;

namespace BibliotekaReservationEvaluationTests.Tests;

[TestFixture]
[NonParallelizable]
public class UiReservationTestDataTests
{
    [Test]
    [Timeout(60000)]
    public async Task ExistingUi01ToUi03_Should_HaveCorrectTestData()
    {
        await using var context = SqlServerTestDatabase.CreateContext();

        var knjigaUi01 = await context.Knjige
            .Include(k => k.PrimerciKnjige)
            .SingleAsync(k => k.ISBN == "2054017798551");

        var knjigaUi02 = await context.Knjige
            .Include(k => k.PrimerciKnjige)
            .SingleAsync(k => k.ISBN == "6560726127791");

        var knjigaUi03 = await context.Knjige
            .Include(k => k.PrimerciKnjige)
            .SingleAsync(k => k.ISBN == "7364626362150");

        var clan = await context.Clanovi
            .SingleAsync(c => c.BrojClanskeKarte == 10388);

        Assert.Multiple(() =>
        {
            //UI01 svi primerci su iznajmljeni
            Assert.That(knjigaUi01.PrimerciKnjige, Is.Not.Empty);

            Assert.That(
                knjigaUi01.PrimerciKnjige!
                    .All(p => p.Status == (int)StatusPrimerka.Iznajmljeno),
                Is.True);

            //UI02 postoji dostupan primerak
            Assert.That(
                knjigaUi02.PrimerciKnjige!
                    .Any(p => p.Status == (int)StatusPrimerka.Dostupno),
                Is.True);

            //UI03 svi primerci su iznajmljeni
            Assert.That(knjigaUi03.PrimerciKnjige, Is.Not.Empty);

            Assert.That(
                knjigaUi03.PrimerciKnjige!
                    .All(p => p.Status == (int)StatusPrimerka.Iznajmljeno),
                Is.True);

            //clan za rezervaciju ima trazene podatke
            Assert.That(clan.Telefon, Is.EqualTo("0610819097"));

            //clanarina vazi
            Assert.That(
                clan.ClanarinaVaziDo,
                Is.GreaterThanOrEqualTo(DateTime.Today));
        });
    }

    [Test]
    [Timeout(60000)]
    public async Task CreateUi04ToUi07_Should_SaveTestData()
    {
        await using var context = SqlServerTestDatabase.CreateContext();

        var builder = new UiTestDataBuilder(context);

        var data = await builder.CreateUi04ToUi07BadContextAsync();

        var rezervacije = await context.Rezervacije
            .AsNoTracking()
            .ToListAsync();

        var ui04NaCekanju = rezervacije
            .SingleOrDefault(r => r.Id == data.Ui04RezervacijaNaCekanjuID);

        var ui04Realizovana = rezervacije
            .SingleOrDefault(r => r.Id == data.Ui04RezervacijaRealizovanaID);

        var ui05 = rezervacije
            .SingleOrDefault(r => r.Id == data.Ui05RezervacijaID);

        var ui06 = rezervacije
            .SingleOrDefault(r => r.Id == data.Ui06RezervacijaID);

        var ui07 = rezervacije
            .SingleOrDefault(r => r.Id == data.Ui07RezervacijaID);

        Assert.Multiple(() =>
        {
            Assert.That(ui04NaCekanju, Is.Not.Null);
            Assert.That(ui04Realizovana, Is.Not.Null);
            Assert.That(ui05, Is.Not.Null);
            Assert.That(ui06, Is.Not.Null);
            Assert.That(ui07, Is.Not.Null);

            Assert.That(
                ui04NaCekanju!.Status,
                Is.EqualTo((int)RezervacijaStatus.Aktivna));

            Assert.That(
                ui04Realizovana!.Status,
                Is.EqualTo((int)RezervacijaStatus.Realizovana));

            Assert.That(
                ui05!.Status,
                Is.EqualTo((int)RezervacijaStatus.Spremna));

            Assert.That(
                ui06!.Status,
                Is.EqualTo((int)RezervacijaStatus.Spremna));

            Assert.That(
                ui07!.Status,
                Is.EqualTo((int)RezervacijaStatus.Istekla));
        });

        TestContext.WriteLine("Uspešno kreirani podaci za UI04–UI07:");
        TestContext.WriteLine($"UI04 – rezervacija na čekanju: {data.Ui04RezervacijaNaCekanjuID}");
        TestContext.WriteLine($"UI04 – realizovana rezervacija: {data.Ui04RezervacijaRealizovanaID}");
        TestContext.WriteLine($"UI05 – ID rezervacije: {data.Ui05RezervacijaID}");
        TestContext.WriteLine($"UI05 – član: {data.Ui05ImeClana}");
        TestContext.WriteLine($"UI05 – knjiga: {data.Ui05NazivKnjige}");
        TestContext.WriteLine($"UI05 – inventarski broj: {data.Ui05InventarskiBroj}");
        TestContext.WriteLine($"UI06 – ID rezervacije: {data.Ui06RezervacijaID}");
        TestContext.WriteLine($"UI06 – knjiga: {data.Ui06NazivKnjige}");
        TestContext.WriteLine($"UI07 – ID rezervacije: {data.Ui07RezervacijaID}");
        TestContext.WriteLine($"UI07 – knjiga: {data.Ui07NazivKnjige}");
    }


    
}
