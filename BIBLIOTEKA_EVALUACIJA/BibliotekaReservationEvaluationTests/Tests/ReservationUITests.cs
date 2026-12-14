
using BibliotekaReservationEvaluationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Playwright;
using Models;

namespace BibliotekaReservationEvaluationTests.Tests;

[TestFixture]
[NonParallelizable]
public class ReservationUITests
{
    private const string Ui01Naziv =
        "UI01 - Bez dostupnih primeraka 4dee14ef68e44938a8283906670063ef";

    private const string Ui02Naziv =
        "UI02 - Dostupan primerak 28c899d31d5f4e69957c84d782d7744a";

    private const string Ui03Naziv =
        "UI03 - Rezervacija knjige 3fc7ebf513154ddf9537c8b999af022d";

    private const string Ui03Isbn = "7364626362150";
    private const int BrojClanskeKarte = 10388;
    private const string Telefon = "0610819097";

    private const int Ui04NaCekanjuId = 2;
    private const int Ui04RealizovanaId = 3;
    private const int Ui05RezervacijaId = 4;
    private const int Ui06RezervacijaId = 5;
    private const int Ui07RezervacijaId = 6;

    private PlaywrightFixture _fixture = null!;

    [SetUp]
    public async Task SetUp()
    {
        _fixture = new PlaywrightFixture();
        await _fixture.StartAsync();
    }

    [TearDown]
    public async Task TearDown()
    {
        await _fixture.DisposeAsync();
    }

    private async Task OtvoriDetaljeKnjigeAsync(string nazivKnjige)
    {
        await _fixture.Page.GotoAsync(
            PlaywrightFixture.FrontendBaseUrl);

        var poljePretrage =
            _fixture.Page.GetByTestId("search-naslov");

        await poljePretrage.FillAsync(nazivKnjige);

        await _fixture.Page
            .GetByTestId("search-button")
            .ClickAsync();

        var rezultati =
            _fixture.Page.GetByTestId("books-grid");

        await rezultati.WaitForAsync();

        var karticaKnjige = _fixture.Page
            .GetByTestId("book-card")
            .Filter(new LocatorFilterOptions
            {
                HasTextString = nazivKnjige
            });

        await karticaKnjige.WaitForAsync();

        await karticaKnjige
            .GetByTestId("book-details-button")
            .ClickAsync();

        await _fixture.Page
            .GetByTestId("bookinfo-overlay")
            .WaitForAsync();
    }

    [Test]
    [Timeout(60000)]
    public async Task UI01_KnjigaBezDostupnihPrimeraka_TrebaDaPrikazeOpcijuRezervacije()
    {
        await OtvoriDetaljeKnjigeAsync(Ui01Naziv);

        await _fixture.Page
            .GetByText("Broj dostupnih primeraka: 0", new()
            {
                Exact = true
            })
            .WaitForAsync();

        var dugmeRezervisi =
            _fixture.Page.GetByTestId("book-rezervisi-button");

        Assert.That(
            await dugmeRezervisi.IsVisibleAsync(),
            Is.True,
            "Opcija za rezervaciju treba da bude vidljiva kada nema dostupnih primeraka.");
    }

    [Test]
    [Timeout(60000)]
    public async Task UI02_KnjigaSaDostupnimPrimerkom_NeTrebaDaPrikazeOpcijuRezervacije()
    {
        await OtvoriDetaljeKnjigeAsync(Ui02Naziv);

        await _fixture.Page
            .GetByText("Broj dostupnih primeraka: 1", new()
            {
                Exact = true
            })
            .WaitForAsync();

        var dugmeRezervisi =
            _fixture.Page.GetByTestId("book-rezervisi-button");

        Assert.That(
            await dugmeRezervisi.CountAsync(),
            Is.EqualTo(0),
            "Opcija za rezervaciju ne treba da postoji kada je primerak dostupan.");
    }

    [Test]
    [Timeout(60000)]
    public async Task UI03_ClanPopunjavaFormu_TrebaDaKreiraRezervaciju()
    {
        //uklanjamo eventualnu prethodnu aktivnu rezervaciju
        //istog clana za istu knjigu da bi test mogao da se ponavlja
        await using (var context =
            SqlServerTestDatabase.CreateContext())
        {
            var clan = await context.Clanovi
                .SingleAsync(c =>
                    c.BrojClanskeKarte == BrojClanskeKarte);

            var knjiga = await context.Knjige
                .SingleAsync(k => k.ISBN == Ui03Isbn);

            await context.Rezervacije
                .Where(r =>
                    r.ClanID == clan.Id &&
                    r.KnjigaID == knjiga.ID &&
                    (r.Status == StatusRezervacije.NaCekanju ||
                     r.Status == StatusRezervacije.SpremnaZaPreuzimanje))
                .ExecuteDeleteAsync();
        }

        await OtvoriDetaljeKnjigeAsync(Ui03Naziv);

        await _fixture.Page
            .GetByText("Broj dostupnih primeraka: 0", new()
            {
                Exact = true
            })
            .WaitForAsync();

        await _fixture.Page
            .GetByTestId("book-rezervisi-button")
            .ClickAsync();

        var forma =
            _fixture.Page.GetByTestId("add-rezervacija-modal");

        await forma.WaitForAsync();

        await _fixture.Page
            .GetByTestId("add-rezervacija-broj-clanske-karte")
            .FillAsync(BrojClanskeKarte.ToString());

        await _fixture.Page
            .GetByTestId("add-rezervacija-telefon")
            .FillAsync(Telefon);

        var response = await _fixture.Page.RunAndWaitForResponseAsync(
            async () =>
            {
                await _fixture.Page
                    .GetByTestId("add-rezervacija-btn")
                    .ClickAsync();
            },
            response =>
                response.Url.Contains(
                    "/Rezervacija/KreirajRezervaciju/") &&
                response.Request.Method == "POST");

        Assert.That(
            response.Status,
            Is.EqualTo(201),
            "Backend treba da vrati HTTP 201 nakon uspešnog kreiranja rezervacije.");

        var rezultat =
            _fixture.Page.GetByTestId("add-rezervacija-uspeh");

        await rezultat.WaitForAsync();

        Assert.That(
            await rezultat.IsVisibleAsync(),
            Is.True);

        await rezultat.GetByText(
            "Rezervacija je uspešno kreirana.",
            new() { Exact = true }
        ).WaitForAsync();

        // provera da je rezervacija upisana u bazu
        await using var verificationContext =
            SqlServerTestDatabase.CreateContext();

        var clanZaProveru = await verificationContext.Clanovi
            .SingleAsync(c =>
                c.BrojClanskeKarte == BrojClanskeKarte);

        var knjigaZaProveru = await verificationContext.Knjige
            .SingleAsync(k => k.ISBN == Ui03Isbn);

        var rezervacija = await verificationContext.Rezervacije
            .SingleAsync(r =>
                r.ClanID == clanZaProveru.Id &&
                r.KnjigaID == knjigaZaProveru.ID &&
                r.Status == StatusRezervacije.NaCekanju);

        Assert.That(
            rezervacija.Status,
            Is.EqualTo(StatusRezervacije.NaCekanju));

        Assert.That(
            rezervacija.PrimerakID,
            Is.Null,
            "Rezervacija treba da bude na čekanju jer trenutno nema dostupnog primerka.");
    }


   
    [Test]
    [Timeout(60000)]
    public async Task UI04_ListaRezervacija_TrebaDaBudeSortiranaHronoloski()
    {
        await PrijaviBibliotekaraAsync();

        
        var filter = _fixture.Page.GetByTestId("rezervacije-filter");


        await filter.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = 15000
        });

        var opcije = await filter.EvaluateAsync<string>(
            "element => Array.from(element.options)" +
            ".map(option => `value=${option.value}, text=${option.text}`)" +
            ".join('\\n')");

        Console.WriteLine($"Opcije filtera:\n{opcije}");


        var listaRezervacija =
            _fixture.Page.Locator(
                "[data-testid^='rezervacija-card-']");

        await listaRezervacija.First.WaitForAsync();

        await _fixture.Page
            .GetByTestId($"rezervacija-card-{Ui07RezervacijaId}")
            .WaitForAsync();


        var prikazaniIdJevi = await listaRezervacija
            .EvaluateAllAsync<string[]>(
                "elements => elements.map(element => " +
                "element.getAttribute('data-testid'))");

        var indeksNaCekanju = Array.IndexOf(
            prikazaniIdJevi,
            $"rezervacija-card-{Ui04NaCekanjuId}");

        var indeksRealizovane = Array.IndexOf(
            prikazaniIdJevi,
            $"rezervacija-card-{Ui04RealizovanaId}");

        var indeksUi05 = Array.IndexOf(
            prikazaniIdJevi,
            $"rezervacija-card-{Ui05RezervacijaId}");

        var indeksUi06 = Array.IndexOf(
            prikazaniIdJevi,
            $"rezervacija-card-{Ui06RezervacijaId}");

        var indeksUi07 = Array.IndexOf(
            prikazaniIdJevi,
            $"rezervacija-card-{Ui07RezervacijaId}");

        Assert.Multiple(() =>
        {
            Assert.That(indeksNaCekanju, Is.GreaterThanOrEqualTo(0));
            Assert.That(indeksRealizovane, Is.GreaterThanOrEqualTo(0));
            Assert.That(indeksUi05, Is.GreaterThanOrEqualTo(0));
            Assert.That(indeksUi06, Is.GreaterThanOrEqualTo(0));
            Assert.That(indeksUi07, Is.GreaterThanOrEqualTo(0));

            //redosled prikaza mora biti po datumu kreiranja
            Assert.That(indeksNaCekanju, Is.LessThan(indeksRealizovane));
            Assert.That(indeksRealizovane, Is.LessThan(indeksUi05));
            Assert.That(indeksUi05, Is.LessThan(indeksUi06));
            Assert.That(indeksUi06, Is.LessThan(indeksUi07));
        });
    }

    [Test]
    [Timeout(60000)]
    public async Task UI05_DetaljiRezervacije_TrebaDaPrikazuClanaKnjiguIPrimerak()
    {
        await PrijaviBibliotekaraAsync();

        string imeClana;
        string nazivKnjige;
        string inventarskiBroj;

        await using (var context = SqlServerTestDatabase.CreateContext())
        {
            var podaci = await context.Rezervacije
                .AsNoTracking()
                .Where(r => r.Id == Ui05RezervacijaId)
                .Select(r => new
                {
                    ImeClana = r.Clan.ImePrezime,
                    NazivKnjige = r.Knjiga.Naziv,
                    InventarskiBroj = r.Primerak!.InventarskiBroj
                })
                .SingleAsync();

            imeClana = podaci.ImeClana;
            nazivKnjige = podaci.NazivKnjige;
            inventarskiBroj = podaci.InventarskiBroj;
        }

        var kartica = _fixture.Page.GetByTestId(
            $"rezervacija-card-{Ui05RezervacijaId}");

        await kartica.WaitForAsync();

        // detalji konkretne rezervacije
        await kartica.GetByTitle("Detalji").ClickAsync();

        var modal = _fixture.Page.GetByTestId(
            "rezervacija-info-modal");

        await modal.WaitForAsync();

        await modal.GetByText(
            imeClana,
            new() { Exact = true }
        ).WaitForAsync();

        await modal.GetByText(
            nazivKnjige,
            new() { Exact = true }
        ).WaitForAsync();

        await modal.GetByText(
            inventarskiBroj,
            new() { Exact = true }
        ).WaitForAsync();

        Assert.That(
            await modal.GetByText(
                imeClana,
                new() { Exact = true }
            ).IsVisibleAsync(),
            Is.True,
            "Detalji rezervacije treba da prikazuju ime člana.");

        Assert.That(
            await modal.GetByText(
                nazivKnjige,
                new() { Exact = true }
            ).IsVisibleAsync(),
            Is.True,
            "Detalji rezervacije treba da prikazuju naziv knjige.");

        Assert.That(
            await modal.GetByText(
                inventarskiBroj,
                new() { Exact = true }
            ).IsVisibleAsync(),
            Is.True,
            "Detalji rezervacije treba da prikazuju dodeljeni primerak.");
    }

    [Test]
    [Timeout(60000)]
    public async Task UI06_RealizacijaRezervacije_TrebaDaPromeniStatus()
    {
        await ResetujUi06RezervacijuAsync();

        await PrijaviBibliotekaraAsync();

        var kartica = _fixture.Page.GetByTestId(
            $"rezervacija-card-{Ui06RezervacijaId}");

        await kartica.WaitForAsync();

        await kartica.GetByText(
            "Spremna za preuzimanje",
            new() { Exact = true }
        ).WaitForAsync();

        // realizacija rezervacije
        var dugmeRealizuj = kartica.GetByTestId(
            $"rezervacija-realizuj-{Ui06RezervacijaId}");

        await dugmeRealizuj.ClickAsync();

        await kartica.GetByText(
            "Realizovana",
            new() { Exact = true }
        ).WaitForAsync();

        Assert.That(
            await kartica.GetByText(
                "Realizovana",
                new() { Exact = true }
            ).IsVisibleAsync(),
            Is.True,
            "Nakon realizacije rezervacija treba da bude prikazana sa statusom Realizovana.");

        // provera u bazi
        await using var verificationContext =
            SqlServerTestDatabase.CreateContext();

        var rezervacija = await verificationContext.Rezervacije
            .Include(r => r.Primerak)
            .SingleAsync(r => r.Id == Ui06RezervacijaId);

        Assert.That(
            rezervacija.Status,
            Is.EqualTo(StatusRezervacije.Realizovana));

        Assert.That(
            rezervacija.Primerak!.Status,
            Is.EqualTo((int)StatusPrimerka.Iznajmljeno));
    }

    [Test]
    [Timeout(60000)]
    public async Task UI07_IsteklaRezervacija_TrebaDaPrikazeStatusIstekla()
    {
        await PrijaviBibliotekaraAsync();

        string nazivKnjige;

        await using (var context = SqlServerTestDatabase.CreateContext())
        {
            nazivKnjige = await context.Rezervacije
                .AsNoTracking()
                .Where(r => r.Id == Ui07RezervacijaId)
                .Select(r => r.Knjiga.Naziv)
                .SingleAsync();
        }

        var kartica = _fixture.Page.GetByTestId(
            $"rezervacija-card-{Ui07RezervacijaId}");

        await kartica.WaitForAsync();

        var status = kartica.GetByText(
            "Istekla",
            new() { Exact = true });

        await status.WaitForAsync();

        Assert.That(
            await status.IsVisibleAsync(),
            Is.True,
            "Istekla rezervacija treba da bude prikazana sa statusom Istekla.");

        Assert.That(
            await kartica.GetByText(
                nazivKnjige,
                new() { Exact = true }
            ).IsVisibleAsync(),
            Is.True);
    }

    private async Task ResetujUi06RezervacijuAsync()
    {
        await using var context =
            SqlServerTestDatabase.CreateContext();

        var rezervacija = await context.Rezervacije
            .Include(r => r.Primerak)
            .Include(r => r.Iznajmljivanje)
            .SingleAsync(r => r.Id == Ui06RezervacijaId);

        // uklanjamo eventualno iznajmljivanje nastalo
        // prethodnim izvrsavanjem UI06 
        if (rezervacija.Iznajmljivanje != null)
        {
            context.Iznajmljivanja.Remove(
                rezervacija.Iznajmljivanje);
        }

        rezervacija.Iznajmljivanje = null;
        rezervacija.IznajmljivanjeID = null;

        rezervacija.Status =
            StatusRezervacije.SpremnaZaPreuzimanje;

        rezervacija.DatumRealizacije = null;
        rezervacija.DatumIsteka = null;
        rezervacija.DatumSpremnosti = DateTime.Now;
        rezervacija.RokZaPreuzimanje = DateTime.Now.AddHours(72);

        rezervacija.Primerak!.Status =
            (int)StatusPrimerka.Rezervisano;

        await context.SaveChangesAsync();
    }


    [Test]
    [Timeout(60000)]
    public async Task UI_PrijavaBibliotekara_TrebaDaOmoguciPristupRezervacijama()
    {
        await PrijaviBibliotekaraAsync();

        Assert.That(
            await _fixture.Page
                .GetByTestId("rezervacije-filter")
                .IsVisibleAsync(),
            Is.True);

        Assert.That(
            await _fixture.Page
                .GetByTestId("user-name")
                .IsVisibleAsync(),
            Is.True);
    }


    private async Task PrijaviBibliotekaraAsync()
    {
        await _fixture.Page.GotoAsync(
            PlaywrightFixture.FrontendBaseUrl);

        await _fixture.Page
            .GetByTestId("login-btn")
            .ClickAsync();

        await _fixture.Page
            .GetByTestId("login-modal")
            .WaitForAsync();

        await _fixture.Page
            .GetByTestId("login-jbr")
            .FillAsync("1001");

        await _fixture.Page
            .GetByTestId("login-lozinka")
            .FillAsync("marko");

        await _fixture.Page
            .GetByTestId("login-submit")
            .ClickAsync();

        await _fixture.Page
            .GetByTestId("user-name")
            .WaitForAsync();

        await _fixture.Page
            .GetByTestId("nav-rezervacije-link")
            .WaitForAsync();

        await _fixture.Page
            .GetByTestId("nav-rezervacije-link")
            .ClickAsync();

        await _fixture.Page
            .GetByTestId("rezervacije-filter")
            .WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15000
            });

       
    }
}
