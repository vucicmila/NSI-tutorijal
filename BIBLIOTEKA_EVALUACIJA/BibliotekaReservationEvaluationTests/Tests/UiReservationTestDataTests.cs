
using BibliotekaReservationEvaluationTests.Infrastructure;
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
            //UI01 svi primerci  iznajmljeni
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
    public async Task CreateUi04ToUi07_Should_CreateCorrectTestData()
    {
        await using var context = SqlServerTestDatabase.CreateContext();

        var builder = new BibliotekaReservationEvaluationTests.TestData
            .UiTestDataBuilder(context);

        var podaci = await builder.CreateUi04ToUi07Async();

        var rezervacije = await context.Rezervacije
            .Include(r => r.Clan)
            .Include(r => r.Knjiga)
            .Include(r => r.Primerak)
            .Include(r => r.Iznajmljivanje)
            .Where(r =>
                r.Id == podaci.Ui04RezervacijaNaCekanjuID ||
                r.Id == podaci.Ui04RezervacijaRealizovanaID ||
                r.Id == podaci.Ui05RezervacijaID ||
                r.Id == podaci.Ui06RezervacijaID ||
                r.Id == podaci.Ui07RezervacijaID)
            .ToListAsync();

        Assert.That(rezervacije, Has.Count.EqualTo(5));

        var ui04NaCekanju = rezervacije.Single(
            r => r.Id == podaci.Ui04RezervacijaNaCekanjuID);

        var ui04Realizovana = rezervacije.Single(
            r => r.Id == podaci.Ui04RezervacijaRealizovanaID);

        var ui05 = rezervacije.Single(
            r => r.Id == podaci.Ui05RezervacijaID);

        var ui06 = rezervacije.Single(
            r => r.Id == podaci.Ui06RezervacijaID);

        var ui07 = rezervacije.Single(
            r => r.Id == podaci.Ui07RezervacijaID);

        Assert.Multiple(() =>
        {
            //UI04 rezervacija na cekanju
            Assert.That(
                ui04NaCekanju.Status,
                Is.EqualTo(StatusRezervacije.NaCekanju));

            Assert.That(ui04NaCekanju.PrimerakID, Is.Null);

            //UI04 realizovana rezervacija
            Assert.That(
                ui04Realizovana.Status,
                Is.EqualTo(StatusRezervacije.Realizovana));

            Assert.That(ui04Realizovana.PrimerakID, Is.Not.Null);
            Assert.That(ui04Realizovana.IznajmljivanjeID, Is.Not.Null);
            Assert.That(ui04Realizovana.Iznajmljivanje, Is.Not.Null);

            Assert.That(
                ui04Realizovana.Primerak!.Status,
                Is.EqualTo((int)StatusPrimerka.Iznajmljeno));

            //UI05 rezervacija spremna za preuzimanje
            Assert.That(
                ui05.Status,
                Is.EqualTo(StatusRezervacije.SpremnaZaPreuzimanje));

            Assert.That(ui05.PrimerakID, Is.Not.Null);

            Assert.That(
                ui05.Primerak!.Status,
                Is.EqualTo((int)StatusPrimerka.Rezervisano));

            Assert.That(ui05.Clan!.ImePrezime,
                Is.EqualTo(podaci.Ui05ImeClana));

            Assert.That(ui05.Knjiga!.Naziv,
                Is.EqualTo(podaci.Ui05NazivKnjige));

            Assert.That(ui05.Primerak.InventarskiBroj,
                Is.EqualTo(podaci.Ui05InventarskiBroj));

            Assert.That(
                ui05.RokZaPreuzimanje,
                Is.GreaterThan(DateTime.Now));

            //UI06 rezervacija spremna za realizaciju
            Assert.That(
                ui06.Status,
                Is.EqualTo(StatusRezervacije.SpremnaZaPreuzimanje));

            Assert.That(ui06.PrimerakID, Is.Not.Null);

            Assert.That(
                ui06.Primerak!.Status,
                Is.EqualTo((int)StatusPrimerka.Rezervisano));

            Assert.That(
                ui06.RokZaPreuzimanje,
                Is.GreaterThan(DateTime.Now));

            //UI07 istekla rezervacija
            Assert.That(
                ui07.Status,
                Is.EqualTo(StatusRezervacije.Istekla));

            Assert.That(ui07.PrimerakID, Is.Null);

            Assert.That(
                ui07.DatumIsteka,
                Is.LessThan(DateTime.Now));

            //hronoloski redosled UI04
            Assert.That(
                ui04NaCekanju.DatumRezervacije,
                Is.LessThan(ui04Realizovana.DatumRezervacije));
        });

        TestContext.WriteLine(
            $"UI04 NaCekanju ID: {podaci.Ui04RezervacijaNaCekanjuID}");

        TestContext.WriteLine(
            $"UI04 Realizovana ID: {podaci.Ui04RezervacijaRealizovanaID}");

        TestContext.WriteLine(
            $"UI05 Rezervacija ID: {podaci.Ui05RezervacijaID}");

        TestContext.WriteLine(
            $"UI06 Rezervacija ID: {podaci.Ui06RezervacijaID}");

        TestContext.WriteLine(
            $"UI07 Rezervacija ID: {podaci.Ui07RezervacijaID}");
    }

}
