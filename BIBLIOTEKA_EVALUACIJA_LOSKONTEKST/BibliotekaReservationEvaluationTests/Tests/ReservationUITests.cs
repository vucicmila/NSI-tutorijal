
using BibliotekaReservationEvaluationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Playwright;
using Models;

namespace BibliotekaReservationEvaluationTests.Tests;

[TestFixture]
[NonParallelizable]
public class ReservationUITests
{
    private const string Ui01Isbn = "2054017798551";
    private const string Ui02Isbn = "6560726127791";
    private const string Ui03Isbn = "7364626362150";

    private const int BrojClanskeKarte = 10388;
    private const string Telefon = "0610819097";

    private const int Ui04NaCekanjuId = 1;
    private const int Ui04RealizovanaId = 2;
    private const int Ui05RezervacijaId = 3;
    private const int Ui06RezervacijaId = 4;
    private const int Ui07RezervacijaId = 5;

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

    private async Task<string> PreuzmiNazivKnjigeAsync(string isbn)
    {
        await using var context = SqlServerTestDatabase.CreateContext();

        return await context.Knjige
            .AsNoTracking()
            .Where(k => k.ISBN == isbn)
            .Select(k => k.Naziv)
            .SingleAsync();
    }

    private async Task OtvoriDetaljeKnjigeAsync(string isbn)
    {
        var nazivKnjige = await PreuzmiNazivKnjigeAsync(isbn);

        await _fixture.Page.GotoAsync(
            PlaywrightFixture.FrontendBaseUrl);

        await _fixture.Page
            .GetByTestId("search-naslov")
            .FillAsync(nazivKnjige);

        await _fixture.Page
            .GetByTestId("search-button")
            .ClickAsync();

        var rezultati = _fixture.Page.GetByTestId("books-grid");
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
            .GetByTestId("rezervacije-search-filter")
            .WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15000
            });
    }

    [Test]
    [Timeout(60000)]
    public async Task UI01_KnjigaBezDostupnihPrimeraka_TrebaDaPrikazeOpcijuRezervacije()
    {
        await OtvoriDetaljeKnjigeAsync(Ui01Isbn);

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
        await OtvoriDetaljeKnjigeAsync(Ui02Isbn);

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
        // istog clana za istu knjigu da bi test mogao da se ponavlja
        await using (var context = SqlServerTestDatabase.CreateContext())
        {
            var clan = await context.Clanovi
                .SingleAsync(c =>
                    c.BrojClanskeKarte == BrojClanskeKarte);

            var knjiga = await context.Knjige
                .SingleAsync(k => k.ISBN == Ui03Isbn);

            await context.Rezervacije
                .Where(r =>
                    r.Clan.Id == clan.Id &&
                    r.Knjiga.ID == knjiga.ID &&
                    (r.Status == (int)RezervacijaStatus.Aktivna ||
                    r.Status == (int)RezervacijaStatus.Spremna))
                .ExecuteDeleteAsync();
        }

        await OtvoriDetaljeKnjigeAsync(Ui03Isbn);

        await _fixture.Page
            .GetByText("Broj dostupnih primeraka: 0", new()
            {
                Exact = true
            })
            .WaitForAsync();

        // clan mora da otvori formu iz detalja knjige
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
                r.Clan.Id == clanZaProveru.Id &&
                r.Knjiga.ID == knjigaZaProveru.ID &&
                r.Status == (int)RezervacijaStatus.Aktivna);

        Assert.That(
            rezervacija.Status,
            Is.EqualTo((int)RezervacijaStatus.Aktivna));

        Assert.That(
            rezervacija.Primerak,
            Is.Null,
            "Rezervacija treba da bude aktivna jer trenutno nema dostupnog primerka.");
    }

    [Test]
    [Timeout(60000)]
    public async Task UI04_ListaRezervacija_TrebaDaBudeSortiranaHronoloski()
    {
        await PrijaviBibliotekaraAsync();

        var filter =
            _fixture.Page.GetByTestId("rezervacije-search-filter");

        await filter.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = 15000
        });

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

            // Redosled prikaza mora odgovarati datumu kreiranja.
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
            inventarskiBroj = podaci.InventarskiBroj!;
        }

        var kartica = _fixture.Page.GetByTestId(
            $"rezervacija-card-{Ui05RezervacijaId}");

        await kartica.WaitForAsync();

        // losa implementacija prikazuje podatke direktno na kartici
        // modal ne postoji 
        var imeClanaElement = kartica.GetByTestId(
            $"rezervacija-ime-prezime-{Ui05RezervacijaId}");

        var nazivKnjigeElement = kartica.GetByTestId(
            $"rezervacija-knjiga-naziv-{Ui05RezervacijaId}");

        await imeClanaElement.WaitForAsync();
        await nazivKnjigeElement.WaitForAsync();

        Assert.That(
            await imeClanaElement.InnerTextAsync(),
            Does.Contain(imeClana),
            "Kartica rezervacije treba da prikazuje ime člana.");

        Assert.That(
            await nazivKnjigeElement.InnerTextAsync(),
            Does.Contain(nazivKnjige),
            "Kartica rezervacije treba da prikazuje naziv knjige.");

        Assert.That(
            await kartica.GetByText(
                inventarskiBroj,
                new() { Exact = true }
            ).IsVisibleAsync(),
            Is.True,
            "Kartica rezervacije treba da prikazuje dodeljeni primerak.");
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

        // losa implementacija ima status Spremna
        await kartica.GetByTestId(
            $"rezervacija-status-{Ui06RezervacijaId}"
        ).GetByText(
            "Spremna",
            new() { Exact = true }
        ).WaitForAsync();

        var dugmeRealizuj = kartica.GetByTestId(
            $"rezervacija-realizuj-{Ui06RezervacijaId}");

        await dugmeRealizuj.ClickAsync();

        await kartica.GetByTestId(
            $"rezervacija-status-{Ui06RezervacijaId}"
        ).GetByText(
            "Realizovana",
            new() { Exact = true }
        ).WaitForAsync();

        Assert.That(
            await kartica.GetByTestId(
                $"rezervacija-status-{Ui06RezervacijaId}"
            ).InnerTextAsync(),
            Is.EqualTo("Realizovana"),
            "Nakon realizacije rezervacija treba da bude prikazana sa statusom Realizovana.");

        // provera stanja u bazi
        await using var verificationContext =
            SqlServerTestDatabase.CreateContext();

        var rezervacija = await verificationContext.Rezervacije
            .Include(r => r.Primerak)
            .SingleAsync(r => r.Id == Ui06RezervacijaId);

        Assert.That(
            rezervacija.Status,
            Is.EqualTo((int)RezervacijaStatus.Realizovana));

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

        var status = kartica.GetByTestId(
            $"rezervacija-status-{Ui07RezervacijaId}");

        await status.GetByText(
            "Istekla",
            new() { Exact = true }
        ).WaitForAsync();

        Assert.That(
            await status.InnerTextAsync(),
            Is.EqualTo("Istekla"),
            "Istekla rezervacija treba da bude prikazana sa statusom Istekla.");

        Assert.That(
            await kartica.GetByText(
                nazivKnjige,
                new() { Exact = true }
            ).IsVisibleAsync(),
            Is.True,
            "Kartica treba da prikazuje naziv knjige za očekivanu rezervaciju.");
    }

    private async Task ResetujUi06RezervacijuAsync()
    {
        await using var context =
            SqlServerTestDatabase.CreateContext();

        var rezervacija = await context.Rezervacije
            .Include(r => r.Primerak)
            .SingleAsync(r => r.Id == Ui06RezervacijaId);

        rezervacija.Status = (int)RezervacijaStatus.Spremna;
        rezervacija.DatumRealizacije = null;
        rezervacija.RokZaPreuzimanje = DateTime.Now.AddHours(72);

        if (rezervacija.Primerak != null)
        {
            rezervacija.Primerak.Status =
                (int)StatusPrimerka.Rezervisano;
        }

        await context.SaveChangesAsync();
    }
}
