
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BibliotekaReservationEvaluationTests.TestData;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Models;
using System.Globalization;

namespace BibliotekaReservationEvaluationTests.Tests;

[TestFixture]
public class ReservationRealizationTests
{
    private CustomWebApplicationFactory _factory = null!;
    private HttpClient _client = null!;

    [SetUp]
    public void SetUp()
    {
        _factory = new CustomWebApplicationFactory();
        _client = _factory.CreateClient();
    }

    [TearDown]
    public void TearDown()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    //R18: rezervacija se uspesno realizuje u roku od 72 sata
    // kreira se novo iznajmljivanje, rezervacija Realizovana,
    // primerak prelazi u Iznajmljeno
    [Test]
    public async Task R18_ReadyReservationWithinDeadline_CreatesLoanAndRealizesReservation()
    {
        var book = await CreateBookWithLoanAsync();

        var reservationResponse = await CreateReservationAsync(
            book.Isbn,
            book.BrojClanskeKarte,
            book.Telefon
        );

        Assert.That(
            reservationResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.Created)
        );

        var reservationId = await GetReservationIdAsync(
            reservationResponse
        );

        var returnResponse = await ReturnLoanAsync(
            book.InventarskiBroj,
            book.BrojClanskeKarte,
            book.DatumIznajmljivanja
        );

        Assert.That(
            returnResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK)
        );

        // rezervacija spremna za preuzimanje
        using (var document = await GetReservationDocumentAsync(reservationId))
        {
            Assert.That(
                document.RootElement.GetProperty("status").GetString(),
                Is.EqualTo("SpremnaZaPreuzimanje")
            );
        }

        // realizacija se obavlja pre isteka roka 
        var realizationResponse = await _client.PostAsync(
            $"/Rezervacija/RealizujRezervaciju/{reservationId}",
            null
        );

        Assert.That(
            realizationResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK)
        );

        using var realizationDocument = await JsonDocument.ParseAsync(
            await realizationResponse.Content.ReadAsStreamAsync()
        );

        var realization = realizationDocument.RootElement;

        var loanId = realization
            .GetProperty("iznajmljivanjeId")
            .GetInt32();

        Assert.Multiple(() =>
        {
            Assert.That(
                realization.GetProperty("id").GetInt32(),
                Is.EqualTo(reservationId)
            );

            Assert.That(
                realization.GetProperty("status").GetString(),
                Is.EqualTo("Realizovana")
            );

            Assert.That(
                realization.GetProperty("brojClanskeKarte").GetInt32(),
                Is.EqualTo(book.BrojClanskeKarte)
            );

            Assert.That(
                realization.GetProperty("knjigaIsbn").GetString(),
                Is.EqualTo(book.Isbn)
            );

            Assert.That(
                realization.GetProperty("primerakInventarskiBroj").GetString(),
                Is.EqualTo(book.InventarskiBroj)
            );

            Assert.That(
                loanId,
                Is.GreaterThan(0)
            );
        });

        // provera statusa rezervacije
        using (var document = await GetReservationDocumentAsync(reservationId))
        {
            Assert.That(
                document.RootElement.GetProperty("status").GetString(),
                Is.EqualTo("Realizovana")
            );
        }

        // provera statusa primerka
        Assert.That(
            await GetCopyStatusAsync(book.InventarskiBroj),
            Is.EqualTo("Iznajmljeno")
        );

        // provera da je za istog clana i primerak kreirano novo
        // aktivno iznajmljivanje sa ID-jem vracenim iz API-ja
        using (var scope = _factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider
                .GetRequiredService<BibliotekaContext>();

            var loan = await context.Iznajmljivanja
                .Include(i => i.Primerak)
                .Include(i => i.Clan)
                .FirstOrDefaultAsync(i =>
                    i.Id == loanId &&
                    i.Primerak!.InventarskiBroj == book.InventarskiBroj &&
                    i.Clan!.BrojClanskeKarte == book.BrojClanskeKarte
                );

            Assert.That(loan, Is.Not.Null);

            Assert.That(
                loan!.DatumVracanja,
                Is.Null,
                "Novo iznajmljivanje mora biti aktivno."
            );
        }
    }

    //R19: pokusaj realizacije nakon isteka roka od 72 sata
    // odbija se, rezervacija postaje Istekla, primerak se oslobadja
    [Test]
    public async Task R19_ReadyReservationAfterDeadline_ExpiresAndReleasesCopy()
    {
        var book = await CreateBookWithLoanAsync();

        var reservationResponse = await CreateReservationAsync(
            book.Isbn,
            book.BrojClanskeKarte,
            book.Telefon
        );

        Assert.That(
            reservationResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.Created)
        );

        var reservationId = await GetReservationIdAsync(
            reservationResponse
        );

        var returnResponse = await ReturnLoanAsync(
            book.InventarskiBroj,
            book.BrojClanskeKarte,
            book.DatumIznajmljivanja
        );

        Assert.That(
            returnResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK)
        );

        // provera da je primerak dodeljen rezervaciji
        Assert.That(
            await GetCopyStatusAsync(book.InventarskiBroj),
            Is.EqualTo("Rezervisano")
        );

        using (var document = await GetReservationDocumentAsync(reservationId))
        {
            Assert.That(
                document.RootElement.GetProperty("status").GetString(),
                Is.EqualTo("SpremnaZaPreuzimanje")
            );
        }

        // istekao rok za preuzimanje
        await SetReservationDeadlineInPastAsync(reservationId);

        var realizationResponse = await _client.PostAsync(
            $"/Rezervacija/RealizujRezervaciju/{reservationId}",
            null
        );

        Assert.That(
            realizationResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.BadRequest)
        );

        // provera da je rezervacija istekla
        using (var document = await GetReservationDocumentAsync(reservationId))
        {
            Assert.That(
                document.RootElement.GetProperty("status").GetString(),
                Is.EqualTo("Istekla")
            );
        }

        // ne postoji sledeca rezervacija, primerak postaje dostupan
        Assert.That(
            await GetCopyStatusAsync(book.InventarskiBroj),
            Is.EqualTo("Dostupno")
        );
    }

    private async Task SetReservationDeadlineInPastAsync(int reservationId)
    {
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<BibliotekaContext>();

        var reservation = await context.Rezervacije
            .FirstAsync(r => r.Id == reservationId);

        reservation.RokZaPreuzimanje = DateTime.Now.AddMinutes(-1);

        await context.SaveChangesAsync();
    }

    private async Task<(
        string Isbn,
        string InventarskiBroj,
        DateTime DatumIznajmljivanja,
        int BrojClanskeKarte,
        string Telefon
    )> CreateBookWithLoanAsync()
    {
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<BibliotekaContext>();

        var builder = new TestDataBuilder(context);

        var zanr = await builder.CreateZanrAsync();
        var autor = await builder.CreateAutorAsync();

        var knjiga = await builder.CreateKnjigaAsync(zanr, autor);

        var primerak = await builder.CreatePrimerakAsync(
            knjiga,
            StatusPrimerka.Iznajmljeno
        );

        var clan = await builder.CreateClanAsync(
            clanarinaVaziDo: _factory.TimeFixture.Now.AddDays(30)
        );

        var datumIznajmljivanja = _factory.TimeFixture.Now.AddDays(-1);

        await builder.CreateIznajmljivanjeAsync(
            clan,
            primerak,
            datumIznajmljivanja: datumIznajmljivanja,
            rokZaVracanje: _factory.TimeFixture.Now.AddDays(7)
        );

        return (
            knjiga.ISBN!,
            primerak.InventarskiBroj!,
            datumIznajmljivanja,
            clan.BrojClanskeKarte,
            clan.Telefon!
        );
    }

    private async Task<HttpResponseMessage> CreateReservationAsync(
        string isbn,
        int brojClanskeKarte,
        string telefon)
    {
        var requestBody = new
        {
            brojClanskeKarte,
            telefon
        };

        return await _client.PostAsJsonAsync(
            $"/Rezervacija/KreirajRezervaciju/{isbn}",
            requestBody
        );
    }

    private static async Task<int> GetReservationIdAsync(
        HttpResponseMessage response)
    {
        using var document = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync()
        );

        return document.RootElement
            .GetProperty("id")
            .GetInt32();
    }

    private async Task<JsonDocument> GetReservationDocumentAsync(int id)
    {
        var response = await _client.GetAsync(
            $"/Rezervacija/PreuzmiRezervaciju/{id}"
        );

        Assert.That(
            response.StatusCode,
            Is.EqualTo(HttpStatusCode.OK),
            $"Preuzimanje rezervacije {id} nije uspelo."
        );

        return await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync()
        );
    }

    private async Task<string> GetCopyStatusAsync(string inventarskiBroj)
    {
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<BibliotekaContext>();

        var primerak = await context.Primerci
            .FirstAsync(p => p.InventarskiBroj == inventarskiBroj);

        return ((StatusPrimerka)primerak.Status).ToString();
    }

    private async Task<HttpResponseMessage> ReturnLoanAsync(
        string inventarskiBroj,
        int brojClanskeKarte,
        DateTime datumIznajmljivanja)
    {
       var formattedDate = datumIznajmljivanja.ToString(
            "dd.MM.yyyy. HH:mm",
            CultureInfo.InvariantCulture
        );

        var query = new Dictionary<string, string>
        {
            ["primerakInventarskiBroj"] = inventarskiBroj,
            ["clanBrojClanskeKarte"] = brojClanskeKarte.ToString(),
            ["datumIznajmljivanja"] = formattedDate
        };

        var queryString = string.Join(
            "&",
            query.Select(p =>
                $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value)}"
            )
        );

        return await _client.PutAsync(
            $"/Iznajmljivanje/VratiIznajmljivanje?{queryString}",
            null
        );
    }
}
