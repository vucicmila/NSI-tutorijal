using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using BibliotekaWebApp.Controllers;
using Models;
using DTO;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace BibliotekaWebAppTests.Controllers
{
    [TestFixture]
    public class ClanControllerTests
    {
        private BibliotekaContext _context = null!;
        private ClanController _controller = null!;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<BibliotekaContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new BibliotekaContext(options);

            var zanr1 = new Zanr { Naziv = "Drama" };
            var zanr2 = new Zanr { Naziv = "Roman" };

            var autor1 = new Autor
            {
                ImePrezime = "Autor 1",
                DatumRodjenja = new DateTime(1970, 1, 1),
                DrzavaRodjenja = "Srbija"
            };

            var autor2 = new Autor
            {
                ImePrezime = "Autor 2",
                DatumRodjenja = new DateTime(1980, 1, 1),
                DrzavaRodjenja = "Srbija"
            };

            var knjiga1 = new Knjiga
            {
                Naziv = "Knjiga 1",
                ISBN = "1234567890",
                GodinaIzdavanja = 2020,
                Jezik = "Srpski",
                Zanr = zanr1,
                Autor = autor1,
                PrimerciKnjige = new List<Primerak>()
            };

            var knjiga2 = new Knjiga
            {
                Naziv = "Knjiga 2",
                ISBN = "0987654321",
                GodinaIzdavanja = 2021,
                Jezik = "Srpski",
                Zanr = zanr2,
                Autor = autor2,
                PrimerciKnjige = new List<Primerak>()
            };

            var primerak1 = new Primerak
            {
                InventarskiBroj = "1001",
                DatumNabavke = DateTime.Now.AddMonths(-3),
                Status = (int)StatusPrimerka.Iznajmljeno,
                Knjiga = knjiga1,
                Iznajmljivanja = new List<Iznajmljivanje>()
            };

            var primerak2 = new Primerak
            {
                InventarskiBroj = "1002",
                DatumNabavke = DateTime.Now.AddMonths(-2),
                Status = (int)StatusPrimerka.Iznajmljeno,
                Knjiga = knjiga2,
                Iznajmljivanja = new List<Iznajmljivanje>()
            };

            knjiga1.PrimerciKnjige.Add(primerak1);
            knjiga2.PrimerciKnjige.Add(primerak2);

            var clan1 = new Clan
            {
                BrojClanskeKarte = 1001,
                ImePrezime = "Petar Petrovic",
                Email = "petar@mail.com",
                Telefon = "0623456789",
                DatumUclanjenja = DateTime.Now.AddYears(-1),
                ClanarinaVaziDo = DateTime.Now.AddMonths(1),
                BesplatnaClanarina = "Ne",
                Iznajmljivanja = new List<Iznajmljivanje>()
            };

            var clan2 = new Clan
            {
                BrojClanskeKarte = 1002,
                ImePrezime = "Ana Anic",
                Email = "ana@mail.com",
                Telefon = "0639876543",
                DatumUclanjenja = DateTime.Now.AddMonths(-6),
                ClanarinaVaziDo = DateTime.Now.AddMonths(6),
                BesplatnaClanarina = "Da",
                Iznajmljivanja = new List<Iznajmljivanje>()
            };

            var iznajmljivanje1 = new Iznajmljivanje
            {
                DatumIznajmljivanja = DateTime.Now.AddDays(-10),
                RokZaVracanje = DateTime.Now.AddDays(-5),
                DatumVracanja = DateTime.Now.AddDays(-3), 
                Primerak = primerak1,
                Clan = clan1
            };

            var iznajmljivanje2 = new Iznajmljivanje
            {
                DatumIznajmljivanja = DateTime.Now.AddDays(-5),
                RokZaVracanje = DateTime.Now.AddDays(5),
                DatumVracanja = null, 
                Primerak = primerak2,
                Clan = clan2
            };

            clan1.Iznajmljivanja.Add(iznajmljivanje1);
            clan2.Iznajmljivanja.Add(iznajmljivanje2);

            primerak1.Iznajmljivanja.Add(iznajmljivanje1);
            primerak2.Iznajmljivanja.Add(iznajmljivanje2);

            _context.Zanrovi.AddRange(zanr1, zanr2);
            _context.Autori.AddRange(autor1, autor2);
            _context.Knjige.AddRange(knjiga1, knjiga2);
            _context.Primerci.AddRange(primerak1, primerak2);
            _context.Clanovi.AddRange(clan1, clan2);
            _context.Iznajmljivanja.AddRange(iznajmljivanje1, iznajmljivanje2);

            _context.SaveChanges();

            _controller = new ClanController(_context);
        }



        [TearDown]
        public void TearDown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        // ----------------- PreuzmiClanove -----------------

        [Test(Description = "PreuzmiClanove vraća sve članove sortirane po broju članske karte")]
        public async Task PreuzmiClanove_ReturnsAllSorted()
        {
            var result = await _controller.PreuzmiClanove();
            var ok = result as OkObjectResult;
            var lista = (ok!.Value as System.Collections.IEnumerable)!.Cast<object>().ToList();

            Assert.That(lista.Count, Is.EqualTo(2));
            var brojevi = lista.Select(c => (int)c.GetType().GetProperty("BrojClanskeKarte")!.GetValue(c)!).ToList();
            CollectionAssert.AreEqual(brojevi.OrderBy(n => n).ToList(), brojevi);
        }

        [Test(Description = "PreuzmiClanove vraća praznu listu kada nema članova")]
        public async Task PreuzmiClanove_Empty_ReturnsEmptyList()
        {
            _context.Clanovi.RemoveRange(_context.Clanovi);
            await _context.SaveChangesAsync();

            var result = await _controller.PreuzmiClanove();
            var ok = result as OkObjectResult;
            var lista = (ok!.Value as System.Collections.IEnumerable)!.Cast<object>().ToList();

            Assert.That(lista.Count, Is.EqualTo(0));
        }

        [Test(Description = "PreuzmiClanove vraća BadRequest kada dođe do izuzetka")]
        public async Task PreuzmiClanove_ContextThrows_ReturnsBadRequest()
        {
            var brokenController = new ClanController(null!);

            var result = await brokenController.PreuzmiClanove();

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ----------------- PreuzmiClana -----------------

        [Test(Description = "PreuzmiClana vraća tačnog člana po broju članske karte")]
        public async Task PreuzmiClana_Valid_ReturnsMember()
        {
            var result = await _controller.PreuzmiClana(1001);
            var ok = result as OkObjectResult;
            var clan = ok!.Value!;

            Assert.That((int)clan.GetType().GetProperty("BrojClanskeKarte")!.GetValue(clan)!, Is.EqualTo(1001));
        }

        [Test(Description = "PreuzmiClana vraća NotFound kada član ne postoji")]
        public async Task PreuzmiClana_NonExistent_ReturnsNotFound()
        {
            var result = await _controller.PreuzmiClana(9999);
            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test(Description = "Ako dođe do greške u kontekstu, PreuzmiClana treba da vrati BadRequest")]
        public async Task PreuzmiClana_ContextThrows_ReturnsBadRequest()
        {
            var brokenController = new ClanController(null!);

            var result = await brokenController.PreuzmiClana(1001);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ----------------- PreuzmiClanaSaIznajmljivanjima -----------------

        [Test(Description = "PreuzmiClanaSaIznajmljivanjima vraća člana sa listom iznajmljivanja")]
        public async Task PreuzmiClanaSaIznajmljivanjima_Valid_ReturnsMemberWithRentals()
        {
            var result = await _controller.PreuzmiClanaSaIznajmljivanjima(1001);
            var ok = result as OkObjectResult;
            var clan = ok!.Value!;
            var iznajmljivanja = clan.GetType().GetProperty("Iznajmljivanja")!.GetValue(clan) as System.Collections.IEnumerable;

            Assert.That(iznajmljivanja, Is.Not.Null);
        }

        [Test(Description = "PreuzmiClanaSaIznajmljivanjima vraća NotFound kada član ne postoji")]
        public async Task PreuzmiClanaSaIznajmljivanjima_NonExistent_ReturnsNotFound()
        {
            var result = await _controller.PreuzmiClanaSaIznajmljivanjima(9999);
            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test(Description = "PreuzmiClanaSaIznajmljivanjima vraća BadRequest kada dođe do greške konteksta")]
        public async Task PreuzmiClanaSaIznajmljivanjima_ContextThrows_ReturnsBadRequest()
        {
            var brokenController = new ClanController(null!);

            var result = await brokenController.PreuzmiClanaSaIznajmljivanjima(1001);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ----------------- PreuzmiClanovePoImenu -----------------

        [Test(Description = "PreuzmiClanovePoImenu vraća listu članova koji odgovaraju imenu")]
        public async Task PreuzmiClanovePoImenu_Valid_ReturnsMembers()
        {
            var result = await _controller.PreuzmiClanovePoImenu("Petar");
            var ok = result as OkObjectResult;
            var lista = (ok!.Value as System.Collections.IEnumerable)!.Cast<object>().ToList();

            Assert.That(lista.Count, Is.EqualTo(1));
        }

        [Test(Description = "PreuzmiClanovePoImenu vraća NotFound kada nema članova sa tim imenom")]
        public async Task PreuzmiClanovePoImenu_NonExistent_ReturnsNotFound()
        {
            var result = await _controller.PreuzmiClanovePoImenu("NePostoji");
            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test(Description = "PreuzmiClanovePoImenu vraća BadRequest kada dođe do greške konteksta")]
        public async Task PreuzmiClanovePoImenu_ContextThrows_ReturnsBadRequest()
        {
            var brokenController = new ClanController(null!);

            var result = await brokenController.PreuzmiClanovePoImenu("Petar");

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ----------------- PreuzmiClanoveSaIznajmljivanjimaPoImenu -----------------

        [Test(Description = "PreuzmiClanoveSaIznajmljivanjimaPoImenu vraća članove sa iznajmljivanjima")]
        public async Task PreuzmiClanoveSaIznajmljivanjimaPoImenu_Valid_ReturnsMembersWithRentals()
        {
            var result = await _controller.PreuzmiClanoveSaIznajmljivanjimaPoImenu("Ana");
            var ok = result as OkObjectResult;
            var lista = (ok!.Value as System.Collections.IEnumerable)!.Cast<object>().ToList();

            Assert.That(lista.Count, Is.EqualTo(1));
            var clan = lista.First();
            var iznajmljivanja = clan.GetType().GetProperty("Iznajmljivanja")!.GetValue(clan) as System.Collections.IEnumerable;
            Assert.That(iznajmljivanja, Is.Not.Null);
        }

        [Test(Description = "PreuzmiClanoveSaIznajmljivanjimaPoImenu vraća NotFound kada nema članova")]
        public async Task PreuzmiClanoveSaIznajmljivanjimaPoImenu_NonExistent_ReturnsNotFound()
        {
            var result = await _controller.PreuzmiClanoveSaIznajmljivanjimaPoImenu("NePostoji");
            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test(Description = "PreuzmiClanoveSaIznajmljivanjimaPoImenu vraća BadRequest kada dođe do greške konteksta")]
        public async Task PreuzmiClanoveSaIznajmljivanjimaPoImenu_ContextThrows_ReturnsBadRequest()
        {
            var brokenController = new ClanController(null!);
            var result = await brokenController.PreuzmiClanoveSaIznajmljivanjimaPoImenu("Ana");
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ---------------------- GetNajveciBrojClanskeKarte ----------------------

        [Test(Description = "GetNajveciBrojClanskeKarte vraća najveći broj članske karte iz baze")]
        public async Task GetNajveciBrojClanskeKarte_ReturnsMax()
        {
            var result = await _controller.GetNajveciBrojClanskeKarte();
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult!.Value, Is.GreaterThan(0));
        }

        [Test(Description = "GetNajveciBrojClanskeKarte vraća 100 kada baza nema članova")]
        public async Task GetNajveciBrojClanskeKarte_EmptyDatabase_Returns100()
        {
            _context.Clanovi.RemoveRange(_context.Clanovi);
            await _context.SaveChangesAsync();

            var result = await _controller.GetNajveciBrojClanskeKarte();
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult!.Value, Is.EqualTo(100));
        }

        [Test(Description = "GetNajveciBrojClanskeKarte vraća BadRequest kada kontekst je null")]
        public async Task GetNajveciBrojClanskeKarte_ContextThrows_ReturnsBadRequest()
        {
            var brokenController = new ClanController(null!);

            var result = await brokenController.GetNajveciBrojClanskeKarte();

            Assert.That(result.Result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ---------------------- DodajClana ----------------------

        [Test(Description = "DodajClana uspešno dodaje novog člana")]
        public async Task DodajClana_ValidDTO_AddsMember()
        {
            var dto = new ClanDTO
            {
                ImePrezime = "Test Test",
                Email = "test@test.com",
                Telefon = "061234567",
                DatumUclanjenja = System.DateTime.Now.AddDays(-1),
                ClanarinaVaziDo = System.DateTime.Now.AddYears(1),
                BesplatnaClanarina = "Ne"
            };

            var result = await _controller.DodajClana(12345, dto);
            var okResult = result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult!.Value!.ToString(), Does.Contain("Član je dodat!"));
        }

        [Test(Description = "DodajClana vraća BadRequest za nevalidan broj članske karte")]
        public async Task DodajClana_InvalidCardNumber_ReturnsBadRequest()
        {
            var dto = new ClanDTO { ImePrezime = "Test", Telefon = "061234567", DatumUclanjenja = System.DateTime.Now, ClanarinaVaziDo = System.DateTime.Now.AddYears(1), BesplatnaClanarina = "Ne" };
            var result = await _controller.DodajClana(50, dto);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test(Description = "DodajClana vraća BadRequest kada je broj članske karte već postojeći")]
        public async Task DodajClana_ExistingCardNumber_ReturnsBadRequest()
        {
            var dto = new ClanDTO { ImePrezime = "Test", Telefon = "061234567", DatumUclanjenja = System.DateTime.Now, ClanarinaVaziDo = System.DateTime.Now.AddYears(1), BesplatnaClanarina = "Ne" };
            var result = await _controller.DodajClana(1001, dto);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ---------------------- ObnoviClanarinu ----------------------

        [Test(Description = "ObnoviClanarinu uspešno produžava članarinu")]
        public async Task ObnoviClanarinu_ValidMember_UpdatesDate()
        {
            await _controller.ObnoviClanarinu(1001);

            var clan = _context.Clanovi.First(c => c.BrojClanskeKarte == 1001);

            Assert.That(clan.ClanarinaVaziDo, Is.GreaterThan(DateTime.Now));
        }

        [Test(Description = "ObnoviClanarinu vraća BadRequest kada član ne postoji")]
        public async Task ObnoviClanarinu_NonExistingMember_ReturnsBadRequest()
        {
            var result = await _controller.ObnoviClanarinu(999999);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test(Description = "ObnoviClanarinu baca izuzetak kada je kontekst null")]
        public void ObnoviClanarinu_ContextThrows_ThrowsException()
        {
            var brokenController = new ClanController(null!);

            Assert.ThrowsAsync<NullReferenceException>(async () =>
                await brokenController.ObnoviClanarinu(12345)
            );
        }

        // ---------------------- PromeniClana ----------------------

        [Test(Description = "PromeniClana uspešno menja podatke člana")]
        public async Task PromeniClana_ValidUpdate_UpdatesMember()
        {
            var clan = _context.Clanovi.First();
            var dto = new ClanDTO { ImePrezime = "Promenjen Test", Telefon = clan.Telefon, DatumUclanjenja = clan.DatumUclanjenja, ClanarinaVaziDo = clan.ClanarinaVaziDo, BesplatnaClanarina = "Ne" };
            var result = await _controller.PromeniClana(clan.BrojClanskeKarte, dto);
            Assert.That(result, Is.TypeOf<OkObjectResult>());
        }

        [Test(Description = "PromeniClana vraća BadRequest kada član ne postoji")]
        public async Task PromeniClana_NonExistingMember_ReturnsBadRequest()
        {
            var dto = new ClanDTO { ImePrezime = "Test", Telefon = "061234567", DatumUclanjenja = System.DateTime.Now, ClanarinaVaziDo = System.DateTime.Now.AddYears(1), BesplatnaClanarina = "Ne" };
            var result = await _controller.PromeniClana(999999, dto);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test(Description = "PromeniClana vraća BadRequest kada broj telefona nije jedinstven")]
        public async Task PromeniClana_ExistingPhoneNumber_ReturnsBadRequest()
        {
            var dto = new ClanDTO { ImePrezime = "Test", Telefon = "0639876543", DatumUclanjenja = System.DateTime.Now, ClanarinaVaziDo = System.DateTime.Now.AddYears(1), BesplatnaClanarina = "Ne" };
            var result = await _controller.PromeniClana(1001, dto);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ---------------------- ObrisiClana ----------------------

        [Test(Description = "ObrisiClana uspešno briše člana sa vraćenim iznajmljivanjima")]
        public async Task ObrisiClana_ValidMember_DeletesMember()
        {
            var result = await _controller.ObrisiClana(1001);
            Assert.That(result, Is.TypeOf<OkObjectResult>());
        }

        [Test(Description = "ObrisiClana vraća BadRequest ako član ima iznajmljene knjige")]
        public async Task ObrisiClana_MemberHasLoans_ReturnsBadRequest()
        {
            var result = await _controller.ObrisiClana(1002);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }
        
        [Test(Description = "ObrisiClana baca izuzetak kada je kontekst null")]
        public void ObrisiClana_ContextThrows_ThrowsException()
        {
            var brokenController = new ClanController(null!);

            Assert.ThrowsAsync<NullReferenceException>(async () =>
            {
                await brokenController.ObrisiClana(12345);
            });
        }

    }
}
