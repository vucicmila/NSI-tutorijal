using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BibliotekaReservationEvaluationTests.TestData;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Models;
using System.Globalization;

[TestFixture]
public class ReservationCreationTests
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

    //R01: uspesno kreiranje rezervacije kada nema dostupnih primeraka
    [Test]
    public async Task R01_ValidMemberAndNoAvailableCopies_CreatesReservation()
    {
        var member = await CreateValidMemberAsync();
        var book = await CreateBookWithoutAvailableCopiesAsync();

        var response = await CreateReservationAsync(
            book.Isbn,
            member.BrojClanskeKarte,
            member.Telefon
        );

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        using var document = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync()
        );

        var root = document.RootElement;

        Assert.Multiple(() =>
        {
            Assert.That(root.GetProperty("status").GetString(),
                Is.EqualTo("NaCekanju"));

            Assert.That(root.GetProperty("knjigaIsbn").GetString(),
                Is.EqualTo(book.Isbn));

            Assert.That(root.GetProperty("brojClanskeKarte").GetInt32(),
                Is.EqualTo(member.BrojClanskeKarte));

            Assert.That(root.GetProperty("telefon").GetString(),
                Is.EqualTo(member.Telefon));
        });

        Assert.That(await GetReservationCountAsync(), Is.EqualTo(1));
    }

    //R02: rezervacija nije dozvoljena ako postoji dostupan primerak
    [Test]
    public async Task R02_AvailableCopyExists_RejectsReservation()
    {
        var member = await CreateValidMemberAsync();
        var book = await CreateBookWithAvailableCopyAsync();

        var response = await CreateReservationAsync(
            book.Isbn,
            member.BrojClanskeKarte,
            member.Telefon
        );

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(await GetReservationCountAsync(), Is.EqualTo(0));
    }

    //R03: rezervacija nije dozvoljena ako clan ne postoji
    [Test]
    public async Task R03_MemberDoesNotExist_RejectsReservation()
    {
        var book = await CreateBookWithoutAvailableCopiesAsync();

        const int nonExistingCardNumber = 99999;
        const string phone = "0612345678";

        var response = await CreateReservationAsync(
            book.Isbn,
            nonExistingCardNumber,
            phone
        );

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(await GetReservationCountAsync(), Is.EqualTo(0));
    }

    //R04: rezervacija nije dozvoljena ako telefon ne odgovara clanu
    [Test]
    public async Task R04_PhoneDoesNotMatchMember_RejectsReservation()
    {
        var member = await CreateValidMemberAsync();
        var book = await CreateBookWithoutAvailableCopiesAsync();

        var wrongPhone = member.Telefon == "0612345678"
            ? "0698765432"
            : "0612345678";

        var response = await CreateReservationAsync(
            book.Isbn,
            member.BrojClanskeKarte,
            wrongPhone
        );

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(await GetReservationCountAsync(), Is.EqualTo(0));
    }

    //R05: rezervacija nije dozvoljena ako je clanarina istekla
    [Test]
    public async Task R05_ExpiredMembership_RejectsReservation()
    {
        var member = await CreateMemberAsync(
            _factory.TimeFixture.Now.AddDays(-1)
        );

        var book = await CreateBookWithoutAvailableCopiesAsync();

        var response = await CreateReservationAsync(
            book.Isbn,
            member.BrojClanskeKarte,
            member.Telefon
        );

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(await GetReservationCountAsync(), Is.EqualTo(0));
    }

    //R06: rezervacija nije dozvoljena ako clan ima prekoraceno nevraceno iznajmljivanje
    [Test]
    public async Task R06_OverdueUnreturnedLoan_RejectsReservation()
    {
        var now = _factory.TimeFixture.Now;

        var member = await CreateValidMemberAsync();
        var book = await CreateBookWithoutAvailableCopiesAsync();

        await CreateOverdueLoanAsync(
            member.BrojClanskeKarte,
            book.Isbn,
            now
        );

        var response = await CreateReservationAsync(
            book.Isbn,
            member.BrojClanskeKarte,
            member.Telefon
        );

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(await GetReservationCountAsync(), Is.EqualTo(0));
    }

    //R07: clan ne moze da ima dve aktivne rezervacije iste knjige
    // proverava aktivnu rezervaciju NaCekanju
    [Test]
    public async Task R07_ExistingWaitingReservation_RejectsSecondReservation()
    {
        var member = await CreateValidMemberAsync();
        var book = await CreateBookWithoutAvailableCopiesAsync();

        var firstResponse = await CreateReservationAsync(
            book.Isbn,
            member.BrojClanskeKarte,
            member.Telefon
        );

        Assert.That(firstResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        var secondResponse = await CreateReservationAsync(
            book.Isbn,
            member.BrojClanskeKarte,
            member.Telefon
        );

        Assert.That(secondResponse.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(await GetReservationCountAsync(), Is.EqualTo(1));
    }

    //R07: clan ne moze da ima dve aktivne rezervacije iste knjige
    // proverava rezervaciju SpremnaZaPreuzimanje
    [Test]
    public async Task R07_ExistingReadyReservation_RejectsSecondReservation()
    {
        var book = await CreateBookWithLoanAsync();

        var firstResponse = await CreateReservationAsync(
            book.Isbn,
            book.BrojClanskeKarte,
            book.Telefon
        );

        Assert.That(
            firstResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.Created)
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
            await GetFirstReservationStatusAsync(),
            Is.EqualTo("SpremnaZaPreuzimanje")
        );

        var secondResponse = await CreateReservationAsync(
            book.Isbn,
            book.BrojClanskeKarte,
            book.Telefon
        );

        Assert.That(
            secondResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.BadRequest)
        );

        Assert.That(await GetReservationCountAsync(), Is.EqualTo(1));
    }

    //R08: aktivna rezervacija druge knjige ne sprecava novu rezervaciju
    [Test]
    public async Task R08_ExistingReservationForAnotherBook_AllowsNewReservation()
    {
        var member = await CreateValidMemberAsync();

        var firstBook = await CreateBookWithoutAvailableCopiesAsync();
        var secondBook = await CreateBookWithoutAvailableCopiesAsync();

        var firstResponse = await CreateReservationAsync(
            firstBook.Isbn,
            member.BrojClanskeKarte,
            member.Telefon
        );

        Assert.That(firstResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        var secondResponse = await CreateReservationAsync(
            secondBook.Isbn,
            member.BrojClanskeKarte,
            member.Telefon
        );

        Assert.That(secondResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        Assert.That(await GetReservationCountAsync(), Is.EqualTo(2));
    }

    //R09: clan moze ponovo da rezervise knjigu ako je prethodna rezervacija realizovana
    [Test]
    public async Task R09_PreviousReservationRealized_AllowsNewReservation()
    {
        var book = await CreateBookWithLoanAsync();

        var firstResponse = await CreateReservationAsync(
            book.Isbn,
            book.BrojClanskeKarte,
            book.Telefon
        );

        Assert.That(
            firstResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.Created)
        );

        using var firstDocument = await JsonDocument.ParseAsync(
            await firstResponse.Content.ReadAsStreamAsync()
        );

        var reservationId = firstDocument.RootElement
            .GetProperty("id")
            .GetInt32();

        var returnResponse = await ReturnLoanAsync(
            book.InventarskiBroj,
            book.BrojClanskeKarte,
            book.DatumIznajmljivanja
        );

        Assert.That(
            returnResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK)
        );

        var realizationResponse = await _client.PostAsync(
            $"/Rezervacija/RealizujRezervaciju/{reservationId}",
            null
        );

        Assert.That(
            realizationResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK)
        );

        Assert.That(
            await GetFirstReservationStatusAsync(),
            Is.EqualTo("Realizovana")
        );

        var secondResponse = await CreateReservationAsync(
            book.Isbn,
            book.BrojClanskeKarte,
            book.Telefon
        );

        Assert.That(
            secondResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.Created)
        );

        Assert.That(await GetReservationCountAsync(), Is.EqualTo(2));
    }

    //R09: clan moze ponovo da rezervise knjigu ako je prethodna rezervacija istekla
    [Test]
    public async Task R09_PreviousReservationExpired_AllowsNewReservation()
    {
        var book = await CreateBookWithLoanAsync();

        var secondMember = await CreateValidMemberAsync();

        // prvi clan kreira rezervaciju
        var firstResponse = await CreateReservationAsync(
            book.Isbn,
            book.BrojClanskeKarte,
            book.Telefon
        );

        Assert.That(
            firstResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.Created)
        );

        using var firstDocument = await JsonDocument.ParseAsync(
            await firstResponse.Content.ReadAsStreamAsync()
        );

        var firstReservationId = firstDocument.RootElement
            .GetProperty("id")
            .GetInt32();

        // drugi clan se dodaje u red cekanja
        var secondResponse = await CreateReservationAsync(
            book.Isbn,
            secondMember.BrojClanskeKarte,
            secondMember.Telefon
        );

        Assert.That(
            secondResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.Created)
        );

        // vracanje primerka, prvi clan dobija primerak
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
            await GetFirstReservationStatusAsync(),
            Is.EqualTo("SpremnaZaPreuzimanje")
        );

        //rok prve rezervacije u proslost
        await SetReservationDeadlineInPastAsync(firstReservationId);

        //obradu isteklih rezervacija
        var listResponse = await _client.GetAsync(
            "/Rezervacija/PreuzmiSveRezervacije"
        );
        
        Assert.That(
            listResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK)
        );

        //prva rezervacija istekla, primerak je dodeljen drugom clanu
        using var document = await JsonDocument.ParseAsync(
            await listResponse.Content.ReadAsStreamAsync()
        );

        var reservations = document.RootElement;

        Assert.That(
            reservations[0].GetProperty("status").GetString(),
            Is.EqualTo("Istekla")
        );

        Assert.That(
            reservations[1].GetProperty("status").GetString(),
            Is.EqualTo("SpremnaZaPreuzimanje")
        );

        //prvi clan moze ponovo da rezervise istu knjigu
        var newResponse = await CreateReservationAsync(
            book.Isbn,
            book.BrojClanskeKarte,
            book.Telefon
        );

        Assert.That(
            newResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.Created)
        );

        Assert.That(await GetReservationCountAsync(), Is.EqualTo(3));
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

    private async Task<int> GetReservationCountAsync()
    {
        var response = await _client.GetAsync(
            "/Rezervacija/PreuzmiSveRezervacije"
        );

        Assert.That(
            response.StatusCode,
            Is.EqualTo(HttpStatusCode.OK),
            "Preuzimanje liste rezervacija nije uspelo."
        );

        using var document = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync()
        );

        Assert.That(
            document.RootElement.ValueKind,
            Is.EqualTo(JsonValueKind.Array),
            "Lista rezervacija mora biti JSON niz."
        );

        return document.RootElement.GetArrayLength();
    }

    private async Task<(int BrojClanskeKarte, string Telefon)> CreateValidMemberAsync()
    {
        return await CreateMemberAsync(
            _factory.TimeFixture.Now.AddDays(30)
        );
    }

    private async Task<(int BrojClanskeKarte, string Telefon)> CreateMemberAsync(
        DateTime clanarinaVaziDo)
    {
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<BibliotekaContext>();

        var builder = new TestDataBuilder(context);

        var clan = await builder.CreateClanAsync(
            clanarinaVaziDo: clanarinaVaziDo
        );

        return (
            clan.BrojClanskeKarte,
            clan.Telefon!
        );
    }

    private async Task<(string Isbn, string Naziv)> CreateBookWithoutAvailableCopiesAsync()
    {
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<BibliotekaContext>();

        var builder = new TestDataBuilder(context);

        var zanr = await builder.CreateZanrAsync();
        var autor = await builder.CreateAutorAsync();

        var knjiga = await builder.CreateKnjigaAsync(zanr, autor);

        await builder.CreatePrimerakAsync(
            knjiga,
            StatusPrimerka.Iznajmljeno
        );

        return (knjiga.ISBN!, knjiga.Naziv!);
    }

    private async Task<(string Isbn, string Naziv)> CreateBookWithAvailableCopyAsync()
    {
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<BibliotekaContext>();

        var builder = new TestDataBuilder(context);

        var zanr = await builder.CreateZanrAsync();
        var autor = await builder.CreateAutorAsync();

        var knjiga = await builder.CreateKnjigaAsync(zanr, autor);

        await builder.CreatePrimerakAsync(
            knjiga,
            StatusPrimerka.Dostupno
        );

        return (knjiga.ISBN!, knjiga.Naziv!);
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

    private async Task CreateOverdueLoanAsync(
        int brojClanskeKarte,
        string isbn,
        DateTime now)
    {
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<BibliotekaContext>();

        var builder = new TestDataBuilder(context);

        var clan = await context.Clanovi
            .FirstAsync(c => c.BrojClanskeKarte == brojClanskeKarte);

        var knjiga = await context.Knjige
            .FirstAsync(k => k.ISBN == isbn);

        var primerak = await context.Primerci
            .FirstAsync(p => p.Knjiga!.ID == knjiga.ID);

        await builder.CreateIznajmljivanjeAsync(
            clan,
            primerak,
            datumIznajmljivanja: now.AddDays(-10),
            rokZaVracanje: now.AddDays(-1),
            datumVracanja: null
        );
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

    private async Task<string> GetFirstReservationStatusAsync()
    {
        var response = await _client.GetAsync(
            "/Rezervacija/PreuzmiSveRezervacije"
        );

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        using var document = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync()
        );

        var reservations = document.RootElement;

        Assert.That(reservations.GetArrayLength(), Is.GreaterThan(0));

        return reservations[0].GetProperty("status").GetString()!;
    }
}