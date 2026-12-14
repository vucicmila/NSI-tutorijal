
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
public class ReservationExpirationTests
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

    //R20: clanu istice clanarina dok je rezervacija na cekanju
    // rezervacija postaje Istekla
    [Test]
    public async Task R20_MembershipExpiresWhileWaiting_ReservationExpiresOnNextProcessing()
    {
        var book = await CreateBookWithLoanAsync(
            membershipValidityDays: 1
        );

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

        // clanarina istekla dok je rezervacija na cekanju
        await SetMembershipExpiryInPastAsync(
            book.BrojClanskeKarte
        );

        // kreiranje druge rezervacije
        // treba da obradi istekle rezervacije
        var triggerBook = await CreateBookWithLoanAsync();

        var triggerResponse = await CreateReservationAsync(
            triggerBook.Isbn,
            triggerBook.BrojClanskeKarte,
            triggerBook.Telefon
        );

        Assert.That(
            triggerResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.Created)
        );

        using var document = await GetReservationDocumentAsync(reservationId);

        Assert.That(
            document.RootElement.GetProperty("status").GetString(),
            Is.EqualTo("Istekla")
        );

    
        Assert.That(
            document.RootElement.GetProperty("primerakInventarskiBroj").ValueKind,
            Is.EqualTo(JsonValueKind.Null)
        );
    }

    //R21: clanarina istice nakon sto rezervacija postane spremna
    // realizacija se odbija, rezervacija i primerak ostaju spremni
    // do isteka roka za preuzimanje
    [Test]
    public async Task R21_MembershipExpiresAfterAssignment_RealizationIsRejectedButReservationRemainsReady()
    {
        var book = await CreateBookWithLoanAsync(
            membershipValidityDays: 1
        );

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

        Assert.That(
            await GetReservationStatusAsync(reservationId),
            Is.EqualTo("SpremnaZaPreuzimanje")
        );

        // clanarina istice, rok za preuzimanje jos nije istekao
        await SetMembershipExpiryInPastAsync(
            book.BrojClanskeKarte
        );

        var realizationResponse = await _client.PostAsync(
            $"/Rezervacija/RealizujRezervaciju/{reservationId}",
            null
        );

        Assert.That(
            realizationResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.BadRequest)
        );

        var reservationStatus = await GetReservationStatusAsync(reservationId);
        var copyStatus = await GetCopyStatusAsync(book.InventarskiBroj);

        Assert.Multiple(() =>
        {
            Assert.That(
                reservationStatus,
                Is.EqualTo("SpremnaZaPreuzimanje")
            );

            Assert.That(
                copyStatus,
                Is.EqualTo("Rezervisano")
            );
        });
    }

    //R22: ako istekne rok za preuzimanje, rezervacija prvog clana istice,
    // primerak se dodeljuje sledecem odgovarajucem clanu
    [Test]
    public async Task R22_PickupDeadlineExpires_AssignsCopyToNextEligibleReservation()
    {
        var book = await CreateBookWithLoanAsync();

        var firstMember = await CreateValidMemberAsync();
        var secondMember = await CreateValidMemberAsync();

        var firstResponse = await CreateReservationAsync(
            book.Isbn,
            firstMember.BrojClanskeKarte,
            firstMember.Telefon
        );

        Assert.That(
            firstResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.Created)
        );

        var firstReservationId = await GetReservationIdAsync(firstResponse);

        _factory.TimeFixture.Advance(TimeSpan.FromSeconds(1));

        var secondResponse = await CreateReservationAsync(
            book.Isbn,
            secondMember.BrojClanskeKarte,
            secondMember.Telefon
        );

        Assert.That(
            secondResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.Created)
        );

        var secondReservationId = await GetReservationIdAsync(secondResponse);

        var returnResponse = await ReturnLoanAsync(
            book.InventarskiBroj,
            book.BrojClanskeKarte,
            book.DatumIznajmljivanja
        );

        Assert.That(
            returnResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK)
        );

        Assert.That(
            await GetReservationStatusAsync(firstReservationId),
            Is.EqualTo("SpremnaZaPreuzimanje")
        );

        Assert.That(
            await GetReservationStatusAsync(secondReservationId),
            Is.EqualTo("NaCekanju")
        );

        // istekao rok za preuzimanje prvog clana
        await SetReservationDeadlineInPastAsync(firstReservationId);

        // obrada isteka roka
        var triggerBook = await CreateBookWithLoanAsync();

        var triggerResponse = await CreateReservationAsync(
            triggerBook.Isbn,
            triggerBook.BrojClanskeKarte,
            triggerBook.Telefon
        );

        Assert.That(
            triggerResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.Created)
        );

        var firstReservationStatus = await GetReservationStatusAsync(firstReservationId);
        var secondReservationStatus = await GetReservationStatusAsync(secondReservationId);
        var copyStatus = await GetCopyStatusAsync(book.InventarskiBroj);

        Assert.Multiple(() =>
        {
            Assert.That(
                firstReservationStatus,
                Is.EqualTo("Istekla")
            );

             Assert.That(
                secondReservationStatus,
                Is.EqualTo("SpremnaZaPreuzimanje")
            );

            Assert.That(
                copyStatus,
                Is.EqualTo("Rezervisano")
            );
        });

        
        using var secondReservation =
            await GetReservationDocumentAsync(secondReservationId);

        Assert.That(
            secondReservation.RootElement
                .GetProperty("primerakInventarskiBroj")
                .GetString(),
            Is.EqualTo(book.InventarskiBroj)
        );
    }

    //R23: aplikacija je bila ugasena tokom isteka roka
    //nakon ponovnog pokretanja, obrada treba da nadoknadi propusteno isticanje
    [Test]
    public async Task R23_ApplicationRestartsAfterPickupDeadline_ProcessesExpiredReservation()
    {
        // zajednicki sat i baza za oba pokretanja aplikacije
        var timeFixture = new FakeTimeProviderFixture();
        var databaseFixture = new TestDatabaseFixture();

        _client.Dispose();
        _factory.Dispose();

        //prvo pokretanje 
        _factory = new CustomWebApplicationFactory(
            timeFixture,
            databaseFixture
        );

        _client = _factory.CreateClient();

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

        Assert.That(
            await GetReservationStatusAsync(reservationId),
            Is.EqualTo("SpremnaZaPreuzimanje")
        );

        Assert.That(
            await GetCopyStatusAsync(book.InventarskiBroj),
            Is.EqualTo("Rezervisano")
        );

        // rok u buducnosti da bi istekao dok je aplikacija ugasena
        await SetReservationDeadlineAsync(
            reservationId,
            DateTime.Now.AddSeconds(5)
        );

        //gasimo aplikaciju pre isteka roka za preuzimanje
        _client.Dispose();
        _factory.Dispose();

        //rok za preuzimanje istice dok aplikacija ne radi
        await Task.Delay(TimeSpan.FromSeconds(6));

        //drugo pokretanje 
        _factory = new CustomWebApplicationFactory(
            timeFixture,
            databaseFixture
        );

        _client = _factory.CreateClient();

        //BackgroundService treba da obradi istekle rezervacije
        using var document = await GetReservationDocumentAsync(reservationId);

        Assert.That(
            document.RootElement.GetProperty("status").GetString(),
            Is.EqualTo("Istekla")
        );

        Assert.That(
            await GetCopyStatusAsync(book.InventarskiBroj),
            Is.EqualTo("Dostupno")
        );
    }

    private async Task SetMembershipExpiryInPastAsync(
        int brojClanskeKarte)
    {
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<BibliotekaContext>();

        var clan = await context.Clanovi
            .FirstAsync(c => c.BrojClanskeKarte == brojClanskeKarte);

        clan.ClanarinaVaziDo = DateTime.Now.AddDays(-1);

        await context.SaveChangesAsync();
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

    private async Task SetReservationDeadlineAsync(
        int reservationId,
        DateTime deadline)
    {
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<BibliotekaContext>();

        var reservation = await context.Rezervacije
            .FirstAsync(r => r.Id == reservationId);

        reservation.RokZaPreuzimanje = deadline;

        await context.SaveChangesAsync();
    }

    private async Task<(
        string Isbn,
        string InventarskiBroj,
        DateTime DatumIznajmljivanja,
        int BrojClanskeKarte,
        string Telefon
    )> CreateBookWithLoanAsync(int membershipValidityDays = 30)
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
            clanarinaVaziDo: DateTime.Now.AddDays(membershipValidityDays)
        );

        var datumIznajmljivanja = DateTime.Now.AddDays(-1);

        await builder.CreateIznajmljivanjeAsync(
            clan,
            primerak,
            datumIznajmljivanja: datumIznajmljivanja,
            rokZaVracanje: DateTime.Now.AddDays(7)
        );

        return (
            knjiga.ISBN!,
            primerak.InventarskiBroj!,
            datumIznajmljivanja,
            clan.BrojClanskeKarte,
            clan.Telefon!
        );
    }

    private async Task<(int BrojClanskeKarte, string Telefon)> CreateValidMemberAsync()
    {
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<BibliotekaContext>();

        var builder = new TestDataBuilder(context);

        var clan = await builder.CreateClanAsync(
            clanarinaVaziDo: DateTime.Now.AddDays(30)
        );

        return (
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

    private async Task<string> GetReservationStatusAsync(int id)
    {
        using var document = await GetReservationDocumentAsync(id);

        return document.RootElement
            .GetProperty("status")
            .GetString()!;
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
