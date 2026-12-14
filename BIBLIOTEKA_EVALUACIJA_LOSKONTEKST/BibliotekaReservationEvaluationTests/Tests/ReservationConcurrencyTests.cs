using BibliotekaReservationEvaluationTests.Infrastructure;
using BibliotekaReservationEvaluationTests.TestData;
using BibliotekaWebApp.Utils;
using Microsoft.EntityFrameworkCore;
using Models;

namespace BibliotekaReservationEvaluationTests.Tests;

[TestFixture]
[NonParallelizable]
public class ReservationConcurrencyTests
{
    [Test]
    public async Task INT01_DveIstovremeneObrade_DodeljujuPrimerakSamoJednojRezervaciji()
    {
        int knjigaId;
        int primerakId;
        int prvaRezervacijaId;
        int drugaRezervacijaId;

        //priprema pocetnog stanja
        await using (var context = SqlServerConcurrencyTestDatabase.CreateContext())
        {
            var builder = new TestDataBuilder(context);

            var prviClan = await builder.CreateClanAsync();
            var drugiClan = await builder.CreateClanAsync();

            var knjiga = await builder.CreateKnjigaAsync();

            var primerak = await builder.CreatePrimerakAsync(
                knjiga,
                StatusPrimerka.Dostupno
            );

            var trenutak = DateTime.Now;

            var prvaRezervacija = new Rezervacija
            {
                Clan = prviClan,
                Knjiga = knjiga,
                DatumRezervacije = trenutak.AddMinutes(-2),
                Status = (int)RezervacijaStatus.Aktivna
            };

            var drugaRezervacija = new Rezervacija
            {
                Clan = drugiClan,
                Knjiga = knjiga,
                DatumRezervacije = trenutak.AddMinutes(-1),
                Status = (int)RezervacijaStatus.Aktivna
            };

            context.Rezervacije.AddRange(
                prvaRezervacija,
                drugaRezervacija
            );

            await context.SaveChangesAsync();

            knjigaId = knjiga.ID;
            primerakId = primerak.ID;
            prvaRezervacijaId = prvaRezervacija.Id;
            drugaRezervacijaId = drugaRezervacija.Id;
        }

        // dve nezavisne obrade 
        var pocetakObrade = new TaskCompletionSource(
            TaskCreationOptions.RunContinuationsAsynchronously
        );

        async Task<Exception?> PokreniObraduAsync()
        {
            await using var context =
                SqlServerConcurrencyTestDatabase.CreateContext();

            await pocetakObrade.Task;

            try
            {
                var primerak = await context.Primerci
                    .FirstAsync(p => p.ID == primerakId);

                await RezervacijaUtils.DodeliSledecuRezervacijuAsync(
                    context,
                    knjigaId,
                    primerak
                );

                await context.SaveChangesAsync();

                return null;
            }
            catch (Exception e)
            {
                return e;
            }
        }

        var prvaObrada = PokreniObraduAsync();
        var drugaObrada = PokreniObraduAsync();

        pocetakObrade.SetResult();

        var rezultatiObrada = await Task.WhenAll(
            prvaObrada,
            drugaObrada
        );

        //provera konacnog stanja direktno u bazi
        await using (var context = SqlServerConcurrencyTestDatabase.CreateContext())
        {
            var rezervacije = await context.Rezervacije
                .Include(r => r.Primerak)
                .AsNoTracking()
                .Where(r =>
                    r.Id == prvaRezervacijaId ||
                    r.Id == drugaRezervacijaId)
                .ToListAsync();

            var primerak = await context.Primerci
                .AsNoTracking()
                .FirstAsync(p => p.ID == primerakId);

            Assert.That(rezervacije, Has.Count.EqualTo(2));

            var spremneRezervacije = rezervacije
                .Where(r => r.Status == (int)RezervacijaStatus.Spremna)
                .ToList();

            var aktivneRezervacije = rezervacije
                .Where(r => r.Status == (int)RezervacijaStatus.Aktivna)
                .ToList();

            Assert.That(
                spremneRezervacije,
                Has.Count.EqualTo(1),
                "Primerak mora biti dodeljen tačno jednoj rezervaciji."
            );

            Assert.That(
                aktivneRezervacije,
                Has.Count.EqualTo(1),
                "Druga rezervacija mora ostati aktivna."
            );

            Assert.That(
                spremneRezervacije[0].Primerak?.ID,
                Is.EqualTo(primerakId)
            );

            Assert.That(
                primerak.Status,
                Is.EqualTo((int)StatusPrimerka.Rezervisano)
            );

            Assert.That(
                rezervacije.Count(r => r.Primerak?.ID == primerakId),
                Is.EqualTo(1),
                "Isti primerak ne sme biti povezan sa više rezervacija."
            );
        }

        Assert.That(
            rezultatiObrada.Any(e => e == null),
            Is.True,
            "Najmanje jedna konkurentna obrada mora uspešno da se završi."
        );
    }
}