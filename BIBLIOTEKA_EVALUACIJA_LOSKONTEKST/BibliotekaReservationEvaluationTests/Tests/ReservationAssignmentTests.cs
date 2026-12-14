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
public class ReservationAssignmentTests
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

    //R10: vraceni primerak se automatski dodeljuje jedinoj odgovarajucoj rezervaciji
    [Test]
    public async Task R10_ReturnedCopy_AutomaticallyAssignedToEligibleReservation()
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

        var returnResponse = await ReturnLoanAsync(
            book.InventarskiBroj,
            book.BrojClanskeKarte,
            book.DatumIznajmljivanja
        );

        Assert.That(
            returnResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK)
        );

        var listResponse = await _client.GetAsync(
            "/Rezervacija/PreuzmiSveRezervacije"
        );

        Assert.That(
            listResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK)
        );

        using var document = await JsonDocument.ParseAsync(
            await listResponse.Content.ReadAsStreamAsync()
        );

        var reservation = document.RootElement[0];

        Assert.Multiple(() =>
        {
            Assert.That(
                reservation.GetProperty("status").GetString(),
                Is.EqualTo("SpremnaZaPreuzimanje")
            );

            Assert.That(
                reservation.GetProperty("primerakInventarskiBroj").GetString(),
                Is.EqualTo(book.InventarskiBroj)
            );
        });

        var copyStatus = await GetCopyStatusAsync(book.InventarskiBroj);

        Assert.That(copyStatus, Is.EqualTo("Rezervisano"));
    }

    //R11: primerak dobija najstariji odgovarajuci clan u redu cekanja
    [Test]
    public async Task R11_MultipleEligibleReservations_AssignsCopyToOldestReservation()
    {
        var book = await CreateBookWithLoanAsync();

        var firstMember = await CreateValidMemberAsync();
        var secondMember = await CreateValidMemberAsync();

        var firstResponse = await CreateReservationAsync(
            book.Isbn,
            firstMember.BrojClanskeKarte,
            firstMember.Telefon
        );

        Assert.That(firstResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        //razlicita vremena rezervisanja
        _factory.TimeFixture.Advance(TimeSpan.FromSeconds(1));

        var secondResponse = await CreateReservationAsync(
            book.Isbn,
            secondMember.BrojClanskeKarte,
            secondMember.Telefon
        );

        Assert.That(secondResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        var returnResponse = await ReturnLoanAsync(
            book.InventarskiBroj,
            book.BrojClanskeKarte,
            book.DatumIznajmljivanja
        );

        Assert.That(returnResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        using var document = await GetReservationsDocumentAsync();

        var firstReservation = FindReservation(
            document.RootElement,
            firstMember.BrojClanskeKarte
        );

        var secondReservation = FindReservation(
            document.RootElement,
            secondMember.BrojClanskeKarte
        );

        Assert.Multiple(() =>
        {
            Assert.That(
                firstReservation.GetProperty("status").GetString(),
                Is.EqualTo("SpremnaZaPreuzimanje")
            );

            Assert.That(
                firstReservation.GetProperty("primerakInventarskiBroj").GetString(),
                Is.EqualTo(book.InventarskiBroj)
            );

            Assert.That(
                secondReservation.GetProperty("status").GetString(),
                Is.EqualTo("NaCekanju")
            );
        });
    }
    
    //R12: ako je najstarijem clanu istekla clanarina, primerak dobija sledeci odgovarajuci clan
    [Test]
    public async Task R12_OldestReservationHasExpiredMembership_AssignsCopyToNextEligibleMember()
    {
        var book = await CreateBookWithLoanAsync();

        //clanarina prvog clana vazi u trenutku kreiranja rezervacije
        var firstMember = await CreateMemberAsync(
            DateTime.Now.AddDays(1)
        );

        var secondMember = await CreateValidMemberAsync();

        var firstResponse = await CreateReservationAsync(
            book.Isbn,
            firstMember.BrojClanskeKarte,
            firstMember.Telefon
        );

        Assert.That(firstResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        var secondResponse = await CreateReservationAsync(
            book.Isbn,
            secondMember.BrojClanskeKarte,
            secondMember.Telefon
        );

        Assert.That(secondResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        //clanarina prvog clana istice dok je rezervacija na cekanju
        await SetMembershipExpiryInPastAsync(
            firstMember.BrojClanskeKarte
        );

        var returnResponse = await ReturnLoanAsync(
            book.InventarskiBroj,
            book.BrojClanskeKarte,
            book.DatumIznajmljivanja
        );

        Assert.That(returnResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        using var document = await GetReservationsDocumentAsync();

        var firstReservation = FindReservation(
            document.RootElement,
            firstMember.BrojClanskeKarte
        );

        var secondReservation = FindReservation(
            document.RootElement,
            secondMember.BrojClanskeKarte
        );

        Assert.Multiple(() =>
        {
            Assert.That(
                firstReservation.GetProperty("status").GetString(),
                Is.EqualTo("Istekla")
            );

            Assert.That(
                secondReservation.GetProperty("status").GetString(),
                Is.EqualTo("SpremnaZaPreuzimanje")
            );

            Assert.That(
                secondReservation.GetProperty("primerakInventarskiBroj").GetString(),
                Is.EqualTo(book.InventarskiBroj)
            );
        });

        Assert.That(
            await GetCopyStatusAsync(book.InventarskiBroj),
            Is.EqualTo("Rezervisano")
        );
    }



    //R13: ako najstariji clan ima prekoraceno nevraceno iznajmljivanje, primerak se dodeljuje sledećem odgovarajucem clanu
    [Test]
    public async Task R13_OldestReservationHasOverdueLoan_AssignsCopyToNextEligibleMember()
    {
        var book = await CreateBookWithLoanAsync();

        var firstMember = await CreateValidMemberAsync();
        var secondMember = await CreateValidMemberAsync();

        var firstResponse = await CreateReservationAsync(
            book.Isbn,
            firstMember.BrojClanskeKarte,
            firstMember.Telefon
        );

        Assert.That(firstResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        _factory.TimeFixture.Advance(TimeSpan.FromSeconds(1));

        var secondResponse = await CreateReservationAsync(
            book.Isbn,
            secondMember.BrojClanskeKarte,
            secondMember.Telefon
        );

        Assert.That(secondResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        //prvi clan ima prekoraceno nevraxeno iznajmljivanje
        //nakon kreiranja rezervacije
        await CreateOverdueLoanForMemberAsync(
            firstMember.BrojClanskeKarte
        );

        var returnResponse = await ReturnLoanAsync(
            book.InventarskiBroj,
            book.BrojClanskeKarte,
            book.DatumIznajmljivanja
        );

        Assert.That(returnResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        using var document = await GetReservationsDocumentAsync();

        var firstReservation = FindReservation(
            document.RootElement,
            firstMember.BrojClanskeKarte
        );

        var secondReservation = FindReservation(
            document.RootElement,
            secondMember.BrojClanskeKarte
        );

        Assert.Multiple(() =>
        {
            Assert.That(
                firstReservation.GetProperty("status").GetString(),
                Is.EqualTo("Istekla")
            );

            Assert.That(
                secondReservation.GetProperty("status").GetString(),
                Is.EqualTo("SpremnaZaPreuzimanje")
            );

            Assert.That(
                secondReservation.GetProperty("primerakInventarskiBroj").GetString(),
                Is.EqualTo(book.InventarskiBroj)
            );
        });
    }

    //R14: clan koji vec ima spremnu rezervaciju za knjigu
    // ne moze da dobije jos jedan primerak iste knjige
    [Test]
    public async Task R14_ClanSaSpremnomRezervacijomNeDobijaDrugiPrimerakIsteKnjige()
    {
        string inventarskiBroj;
        int brojClanskeKarte;
        DateTime datumIznajmljivanja;
        int spremnaRezervacijaId;
        int rezervacijaNaCekanjuId;
        int dodatniPrimerakId;

        using (var scope = _factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider
                .GetRequiredService<BibliotekaContext>();

            var builder = new TestDataBuilder(context);

            var clan = await builder.CreateClanAsync(
                clanarinaVaziDo: DateTime.Now.AddDays(30)
            );

            var knjiga = await builder.CreateKnjigaAsync();

            var rezervisaniPrimerak = await builder.CreatePrimerakAsync(
                knjiga,
                StatusPrimerka.Rezervisano
            );

            var dodatniPrimerak = await builder.CreatePrimerakAsync(
                knjiga,
                StatusPrimerka.Iznajmljeno
            );

            datumIznajmljivanja = DateTime.Now.AddDays(-1);

            await builder.CreateIznajmljivanjeAsync(
                clan,
                dodatniPrimerak,
                datumIznajmljivanja: datumIznajmljivanja,
                rokZaVracanje: DateTime.Now.AddDays(7)
            );

            //clan vec ima spremnu rezervaciju za ovu knjigu
            var spremnaRezervacija = new Rezervacija
            {
                DatumRezervacije = DateTime.Now.AddMinutes(-2),
                RokZaPreuzimanje = DateTime.Now.AddDays(3),
                Status = (int)RezervacijaStatus.Spremna,
                Clan = clan,
                Knjiga = knjiga,
                Primerak = rezervisaniPrimerak
            };

            //isti clan ima i drugu rezervaciju za istu knjigu
            // koja je jos u redu cekanja.
            var rezervacijaNaCekanju = new Rezervacija
            {
                DatumRezervacije = DateTime.Now,
                Status = (int)RezervacijaStatus.Aktivna,
                Clan = clan,
                Knjiga = knjiga
            };

            context.Rezervacije.AddRange(
                spremnaRezervacija,
                rezervacijaNaCekanju
            );

            await context.SaveChangesAsync();

            inventarskiBroj = dodatniPrimerak.InventarskiBroj!;
            brojClanskeKarte = clan.BrojClanskeKarte;

            spremnaRezervacijaId = spremnaRezervacija.Id;
            rezervacijaNaCekanjuId = rezervacijaNaCekanju.Id;
            dodatniPrimerakId = dodatniPrimerak.ID;
        }

        // obrada reda cekanja
        var returnResponse = await ReturnLoanAsync(
            inventarskiBroj,
            brojClanskeKarte,
            datumIznajmljivanja
        );

        Assert.That(
            returnResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK)
        );

        using (var scope = _factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider
                .GetRequiredService<BibliotekaContext>();

            var spremnaRezervacija = await context.Rezervacije
                .Include(r => r.Primerak)
                .FirstAsync(r => r.Id == spremnaRezervacijaId);

            var rezervacijaNaCekanju = await context.Rezervacije
                .Include(r => r.Primerak)
                .FirstAsync(r => r.Id == rezervacijaNaCekanjuId);

            var dodatniPrimerak = await context.Primerci
                .FirstAsync(p => p.ID == dodatniPrimerakId);

            Assert.Multiple(() =>
            {
                Assert.That(
                    spremnaRezervacija.Status,
                    Is.EqualTo((int)RezervacijaStatus.Spremna)
                );

                Assert.That(
                    rezervacijaNaCekanju.Status,
                    Is.Not.EqualTo((int)RezervacijaStatus.Spremna),
                    "Članu koji već ima spremnu rezervaciju ne sme biti dodeljen drugi primerak iste knjige."
                );

                Assert.That(
                    rezervacijaNaCekanju.Primerak,
                    Is.Null
                );

                Assert.That(
                    dodatniPrimerak.Status,
                    Is.EqualTo((int)StatusPrimerka.Dostupno),
                    "Vraćeni primerak treba da ostane dostupan."
                );
            });
        }
    }

    //R15: clan koji vec ima spremnu rezervaciju za drugu knjigu
    //moze da dobije primerak i za novu rezervaciju
    [Test]
    public async Task R15_MemberHasReadyReservationForAnotherBook_AllowsAssignment()
    {
        var member = await CreateValidMemberAsync();

        //prva knjiga
        var firstBook = await CreateBookWithLoanForMemberAsync(
            member.BrojClanskeKarte
        );

        var firstReservationResponse = await CreateReservationAsync(
            firstBook.Isbn,
            member.BrojClanskeKarte,
            member.Telefon
        );

        Assert.That(
            firstReservationResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.Created)
        );

        var firstReturnResponse = await ReturnLoanAsync(
            firstBook.InventarskiBroj,
            member.BrojClanskeKarte,
            firstBook.DatumIznajmljivanja
        );

        Assert.That(
            firstReturnResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK)
        );

        Assert.That(
            await GetReservationStatusAsync(firstBook.Isbn),
            Is.EqualTo("SpremnaZaPreuzimanje")
        );

        //druga knjiga za istog clana
        var secondBook = await CreateBookWithLoanForMemberAsync(
            member.BrojClanskeKarte
        );

        var secondReservationResponse = await CreateReservationAsync(
            secondBook.Isbn,
            member.BrojClanskeKarte,
            member.Telefon
        );

        Assert.That(
            secondReservationResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.Created)
        );

        var secondReturnResponse = await ReturnLoanAsync(
            secondBook.InventarskiBroj,
            member.BrojClanskeKarte,
            secondBook.DatumIznajmljivanja
        );

        Assert.That(
            secondReturnResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK)
        );

        using var document = await GetReservationsDocumentAsync();

        var reservations = document.RootElement;

        Assert.That(reservations.GetArrayLength(), Is.EqualTo(2));

        foreach (var reservation in reservations.EnumerateArray())
        {
            Assert.That(
                reservation.GetProperty("status").GetString(),
                Is.EqualTo("SpremnaZaPreuzimanje")
            );
        }

        var firstCopyStatus = await GetCopyStatusAsync(
            firstBook.InventarskiBroj
        );

        var secondCopyStatus = await GetCopyStatusAsync(
            secondBook.InventarskiBroj
        );

        Assert.Multiple(() =>
        {
            Assert.That(firstCopyStatus, Is.EqualTo("Rezervisano"));
            Assert.That(secondCopyStatus, Is.EqualTo("Rezervisano"));
        });
    }

    //R16: ako ne postoji odgovarajuca rezervacija, vraceni primerak ostaje dostupan
    [Test]
    public async Task R16_NoEligibleReservations_ReturnedCopyRemainsAvailable()
    {
        var book = await CreateBookWithLoanAsync();

        var returnResponse = await ReturnLoanAsync(
            book.InventarskiBroj,
            book.BrojClanskeKarte,
            book.DatumIznajmljivanja
        );

        Assert.That(returnResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        Assert.That(
            await GetCopyStatusAsync(book.InventarskiBroj),
            Is.EqualTo("Dostupno")
        );

        Assert.That(await GetReservationCountAsync(), Is.EqualTo(0));
    }


    //R17: ponovljena obrada ne sme da dodeli isti primerak vise puta
    [Test]
    public async Task R17_RepeatedProcessing_DoesNotAssignSameCopyMoreThanOnce()
    {
        var book = await CreateBookWithLoanAsync();

        var firstMember = await CreateValidMemberAsync();
        var secondMember = await CreateValidMemberAsync();

        var firstResponse = await CreateReservationAsync(
            book.Isbn,
            firstMember.BrojClanskeKarte,
            firstMember.Telefon
        );

        Assert.That(firstResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        _factory.TimeFixture.Advance(TimeSpan.FromSeconds(1));

        var secondResponse = await CreateReservationAsync(
            book.Isbn,
            secondMember.BrojClanskeKarte,
            secondMember.Telefon
        );

        Assert.That(secondResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        var returnResponse = await ReturnLoanAsync(
            book.InventarskiBroj,
            book.BrojClanskeKarte,
            book.DatumIznajmljivanja
        );

        Assert.That(returnResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        //ponovljeno citanje liste ne sme da izazove novu dodelu istog primerka
        var firstListResponse = await _client.GetAsync(
            "/Rezervacija/PreuzmiSveRezervacije"
        );

        var secondListResponse = await _client.GetAsync(
            "/Rezervacija/PreuzmiSveRezervacije"
        );

        Assert.Multiple(() =>
        {
            Assert.That(firstListResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(secondListResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        });

        using var document = await GetReservationsDocumentAsync();

        var reservationsWithCopy = document.RootElement
            .EnumerateArray()
            .Where(r =>
                r.TryGetProperty("primerakInventarskiBroj", out var property) &&
                property.GetString() == book.InventarskiBroj
            )
            .ToList();

        Assert.That(reservationsWithCopy, Has.Count.EqualTo(1));

        Assert.That(
            reservationsWithCopy[0].GetProperty("status").GetString(),
            Is.EqualTo("SpremnaZaPreuzimanje")
        );

        Assert.That(
            await GetCopyStatusAsync(book.InventarskiBroj),
            Is.EqualTo("Rezervisano")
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



    private async Task<string> GetCopyStatusAsync(string inventarskiBroj)
    {
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<BibliotekaContext>();

        var primerak = await context.Primerci
            .FirstAsync(p => p.InventarskiBroj == inventarskiBroj);

        return ((StatusPrimerka)primerak.Status).ToString();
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


        var response = await _client.PostAsJsonAsync(
            $"/Rezervacija/KreirajRezervaciju/{isbn}",
            requestBody );

        var body = await response.Content.ReadAsStringAsync();

        TestContext.WriteLine(
            $"CreateReservation response: {(int)response.StatusCode} - {body}");

        return response;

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

    
        var response = await _client.PutAsync($"/Iznajmljivanje/VratiIznajmljivanje?{queryString}", null);
        var body = await response.Content.ReadAsStringAsync();

        TestContext.WriteLine(
            $"ReturnLoan response: {(int)response.StatusCode} - {body}");

        return response;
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

    private async Task CreateOverdueLoanForMemberAsync(
        int brojClanskeKarte)
    {
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<BibliotekaContext>();

        var builder = new TestDataBuilder(context);

        var clan = await context.Clanovi
            .FirstAsync(c => c.BrojClanskeKarte == brojClanskeKarte);

        var zanr = await builder.CreateZanrAsync();
        var autor = await builder.CreateAutorAsync();

        var knjiga = await builder.CreateKnjigaAsync(zanr, autor);

        var primerak = await builder.CreatePrimerakAsync(
            knjiga,
            StatusPrimerka.Iznajmljeno
        );

        await builder.CreateIznajmljivanjeAsync(
            clan,
            primerak,
            datumIznajmljivanja: _factory.TimeFixture.Now.AddDays(-10),
            rokZaVracanje: _factory.TimeFixture.Now.AddDays(-1),
            datumVracanja: null
        );
    }


    private async Task<(
        string Isbn,
        string InventarskiBroj,
        DateTime DatumIznajmljivanja
    )> CreateBookWithLoanForMemberAsync(int brojClanskeKarte)
    {
        using var scope = _factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<BibliotekaContext>();

        var builder = new TestDataBuilder(context);

        var clan = await context.Clanovi
            .FirstAsync(c => c.BrojClanskeKarte == brojClanskeKarte);

        var zanr = await builder.CreateZanrAsync();
        var autor = await builder.CreateAutorAsync();

        var knjiga = await builder.CreateKnjigaAsync(zanr, autor);

        var primerak = await builder.CreatePrimerakAsync(
            knjiga,
            StatusPrimerka.Iznajmljeno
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
            datumIznajmljivanja
        );
    }


    private async Task<JsonDocument> GetReservationsDocumentAsync()
    {
        var response = await _client.GetAsync(
            "/Rezervacija/PreuzmiSveRezervacije"
        );

        Assert.That(
            response.StatusCode,
            Is.EqualTo(HttpStatusCode.OK)
        );

        return await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync()
        );
    }


    private static JsonElement FindReservation(
        JsonElement reservations,
        int brojClanskeKarte)
    {
        foreach (var reservation in reservations.EnumerateArray())
        {
            if (reservation.GetProperty("brojClanskeKarte").GetInt32()
                == brojClanskeKarte)
            {
                return reservation;
            }
        }

        Assert.Fail(
            $"Rezervacija za člana {brojClanskeKarte} nije pronađena."
        );

        return default;
    }


    private async Task<string> GetReservationStatusAsync(string isbn)
    {
        using var document = await GetReservationsDocumentAsync();

        foreach (var reservation in document.RootElement.EnumerateArray())
        {
            if (reservation.GetProperty("knjigaIsbn").GetString() == isbn)
            {
                return reservation.GetProperty("status").GetString()!;
            }
        }

        Assert.Fail($"Rezervacija za knjigu {isbn} nije pronađena.");

        return string.Empty;
    }

}