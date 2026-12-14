using System;
using System.Linq;
using System.Threading.Tasks;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using NUnit.Framework;
using BibliotekaWebApp.Controllers;
using Microsoft.AspNetCore.Http;

namespace BibliotekaWebAppTests.Controlers
{

    
    [TestFixture]
    public class KnjigaControllerTests
    {
        private BibliotekaContext _context = null!;
        private KnjigaController _controller = null!;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<BibliotekaContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new BibliotekaContext(options);

            var drama = new Zanr { Naziv = "Drama" };
            var istorijski = new Zanr { Naziv = "Istorijski roman" };

            var andric = new Autor
            {
                ImePrezime = "Ivo Andrić",
                DatumRodjenja = new DateTime(1892, 10, 10),
                DrzavaRodjenja = "Bosna i Hercegovina"
            };

            var selimovic = new Autor
            {
                ImePrezime = "Meša Selimović",
                DatumRodjenja = new DateTime(1910, 4, 25),
                DrzavaRodjenja = "Bosna i Hercegovina"
            };

            var k1 = new Knjiga
            {
                Naziv = "Na Drini ćuprija",
                ISBN = "9788617181035",
                GodinaIzdavanja = 1945,
                Jezik = "Srpski",
                Izdavac = "Prosveta",
                Zanr = istorijski,
                Autor = andric,
                PrimerciKnjige = new List<Primerak>()
            };

            var k2 = new Knjiga
            {
                Naziv = "Travnička hronika",
                ISBN = "9788617181042",
                GodinaIzdavanja = 1945,
                Jezik = "Srpski",
                Izdavac = "Prosveta",
                Zanr = drama,
                Autor = andric,
                PrimerciKnjige = new List<Primerak>()
            };

            var k3 = new Knjiga
            {
                Naziv = "Derviš i smrt",
                ISBN = "9788617181059",
                GodinaIzdavanja = 1966,
                Jezik = "Srpski",
                Izdavac = "BIGZ",
                Zanr = drama,
                Autor = selimovic,
                PrimerciKnjige = new List<Primerak>()
            };

            k1.PrimerciKnjige.Add(new Primerak
            {
                InventarskiBroj = "1000",
                DatumNabavke = DateTime.Now.AddMonths(-6),
                Status = (int)StatusPrimerka.Dostupno
            });

            k3.PrimerciKnjige.Add(new Primerak
            {
                InventarskiBroj = "1001",
                DatumNabavke = DateTime.Now.AddMonths(-2),
                Status = (int)StatusPrimerka.Iznajmljeno
            });

            _context.Knjige.AddRange(k1, k2, k3);
            _context.SaveChanges();

            _controller = new KnjigaController(_context);
        }


        [TearDown]
        public void TearDown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

       // ----------------- PreuzmiSveKnjige -----------------

        [Test(Description = "PreuzmiSveKnjige vraća sve knjige iz baze sortirane po nazivu")]
        public async Task PreuzmiSveKnjige_ReturnsAllSortedByName()
        {
            var result = await _controller.PreuzmiSveKnjige();
            var ok = result as OkObjectResult;
            var lista = (ok!.Value as System.Collections.IEnumerable)!.Cast<object>().ToList();

            Assert.That(lista.Count, Is.GreaterThan(0));
            var nazivi = lista.Select(k => (string)k.GetType().GetProperty("Naziv")!.GetValue(k)!).ToList();
            CollectionAssert.AreEqual(nazivi.OrderBy(n => n).ToList(), nazivi); 
        }

        [Test(Description = "PreuzmiSveKnjige vraća praznu listu kada nema knjiga u bazi")]
        public async Task PreuzmiSveKnjige_Empty_ReturnsEmptyList()
        {
            _context.Knjige.RemoveRange(_context.Knjige);
            await _context.SaveChangesAsync();

            var result = await _controller.PreuzmiSveKnjige();
            var ok = result as OkObjectResult;
            var lista = (ok!.Value as System.Collections.IEnumerable)!.Cast<object>().ToList();

            Assert.That(lista.Count, Is.EqualTo(0)); 
        }

        [Test(Description = "PreuzmiSveKnjige vraća BadRequest kada kontekst baca izuzetak")]
        public async Task PreuzmiSveKnjige_ContextThrows_ReturnsBadRequest()
        {
            var brokenController = new KnjigaController(null!);

            var result = await brokenController.PreuzmiSveKnjige();

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>()); 
        }

        // ----------------- PreuzmiKnjigu -----------------

        [Test(Description = "PreuzmiKnjigu vraća knjigu po ISBN-u")]
        public async Task PreuzmiKnjigu_ValidISBN_ReturnsOk()
        {
            var result = await _controller.PreuzmiKnjigu("9788617181035");
            Assert.That(result, Is.TypeOf<OkObjectResult>());
        }

        [Test(Description = "PreuzmiKnjigu vraća NotFound za nepostojeći ISBN")]
        public async Task PreuzmiKnjigu_InvalidISBN_ReturnsNotFound()
        {
            var result = await _controller.PreuzmiKnjigu("1111111111");
            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test(Description = "PreuzmiKnjigu vraća BadRequest za prosleđen prazan string")]
        public async Task PreuzmiKnjigu_EmptyISBN_ReturnsBadRequest()
        {
            var result = await _controller.PreuzmiKnjigu("");
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }
        
        // ----------------- PreuzmiKnjiguSaPrimercima -----------------

        [Test(Description = "PreuzmiKnjiguSaPrimercima vraća knjigu po ISBN-u i njene primerke")]
        public async Task PreuzmiKnjiguSaPrimercima_ReturnsBookWithCopies()
        {
            var result = await _controller.PreuzmiKnjiguSaPrimercima("9788617181035") as OkObjectResult;
            Assert.That(result, Is.Not.Null);
        }

        [Test(Description = "PreuzmiKnjiguSaPrimercima vraća NotFound za nepostojeći ISBN")]
        public async Task PreuzmiKnjiguSaPrimercima_InvalidISBN_ReturnsNotFound()
        {
            var result = await _controller.PreuzmiKnjiguSaPrimercima("1111111111");
            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test(Description = "PreuzmiKnjiguSaPrimercima vraća BadRequest za prosleđen prazan string")]
        public async Task PreuzmiKnjiguSaPrimercima_EmptyISBN_ReturnsBadRequest()
        {
            var result = await _controller.PreuzmiKnjiguSaPrimercima("");
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ----------------- PreuzmiKnjigePoNazivu -----------------

        [Test(Description = "PreuzmiKnjigePoNazivu vraća knjige koje u nazivu sadrže prosleđeni string")]
        public async Task PreuzmiKnjigePoNazivu_FindsMatches()
        {
            var result = await _controller.PreuzmiKnjigePoNazivu("Drini");
            Assert.That(result, Is.TypeOf<OkObjectResult>());
        }

        [Test(Description = "PreuzmiKnjigePoNazivu vraća poruku da nijedna knjiga u nazivu ne sadrži prosleđeni string")]
        public async Task PreuzmiKnjigePoNazivu_NoMatches_ReturnsMessage()
        {
            var result = await _controller.PreuzmiKnjigePoNazivu("Nepostojeca") as OkObjectResult;
            Assert.That(result!.Value!.ToString(), Does.Contain("nije pronađena"));
        }

        [Test(Description = "PreuzmiKnjigePoNazivu vraća BadRequest kada je prosleđen prazan string")]
        public async Task PreuzmiKnjigePoNazivu_Empty_ReturnsBadRequest()
        {
            var result = await _controller.PreuzmiKnjigePoNazivu("");
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ----------------- PreuzmiKnjigePoNazivuSaPrimercima -----------------

        [Test(Description = "PreuzmiKnjigePoNazivuSaPrimercima vraća knjige sa njihovim primercima koje u nazivu sadrže prosleđeni string")]
        public async Task PreuzmiKnjigePoNazivuSaPrimercima_ReturnsBooks()
        {
            var result = await _controller.PreuzmiKnjigePoNazivuSaPrimercima("Dr");
            Assert.That(result, Is.TypeOf<OkObjectResult>());
        }

        [Test(Description = "PreuzmiKnjiguPoNazivuSaPrimercima vraća poruku da nijedna knjiga u nazivu ne sadrži prosleđeni string")]
        public async Task PreuzmiKnjigePoNazivuSaPrimercima_NoMatches_ReturnsMessage()
        {
            var result = await _controller.PreuzmiKnjigePoNazivuSaPrimercima("Nepostojeca") as OkObjectResult;
            Assert.That(result!.Value!.ToString(), Does.Contain("nije pronađena"));
        }

        [Test(Description = "PreuzmiKnjigePoNazivuSaPrimercima vraća BadRequest kada je prosleđen prazan string")]
        public async Task PreuzmiKnjigePoNazivuSaPrimercima_Empty_ReturnsBadRequest()
        {
            var result = await _controller.PreuzmiKnjigePoNazivuSaPrimercima("");
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ----------------- PreuzmiDostupneKnjige -----------------

        [Test(Description = "PreuzmiDostupneKnjige vraća OkObjectResult sa svim knjigama koje imaju dostupne primerke")]
        public async Task PreuzmiDostupneKnjige_ReturnsOnlyAvailable()
        {
            var result = await _controller.PreuzmiDostupneKnjige();
            Assert.That(result, Is.TypeOf<OkObjectResult>());
        }

        [Test(Description = "PreuzmiDostupneKnjige vraća poruku kada nema dostupnih knjiga")]
        public async Task PreuzmiDostupneKnjige_WhenNoneAvailable_ReturnsMessage()
        {
            foreach (var p in _context.Primerci)
                p.Status = (int)StatusPrimerka.Iznajmljeno;

            _context.SaveChanges();

            var result = await _controller.PreuzmiDostupneKnjige() as OkObjectResult;
            Assert.That(result!.Value!.ToString(), Does.Contain("nema dostupnih"));
        }

        [Test(Description = "PreuzmiDostupneKnjige vraća BadRequest kada kontekst baca izuzetak")]
        public async Task PreuzmiDostupneKnjige_ContextThrows_ReturnsBadRequest()
        {
            var brokenController = new KnjigaController(null!);

            var result = await brokenController.PreuzmiDostupneKnjige();

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ----------------- PretraziKnjige -----------------

        [Test(Description = "PretraziKnjige vraća sve knjige koje odgovaraju zadatom nazivu, žanru i autoru")]
        public async Task PretraziKnjige_ReturnsMatchingBooks()
        {
            var dto = new PretragaKnjigaDTO
            {
                Naziv = "Derviš",
                Zanr = "Drama",
                Autor = "Meša Selimović",
                Dostupno = false
            };

            var result = await _controller.PretraziKnjige(dto) as OkObjectResult;

            Assert.That(result, Is.Not.Null);
            var list = result!.Value as IEnumerable<object>;
            Assert.That(list!.Any(), Is.True);
        }

        [Test(Description = "PretraziKnjige vraća BadRequest kada nema knjiga koje odgovaraju kriterijumu")]
        public async Task PretraziKnjige_NoMatches_ReturnsBadRequest()
        {
            var dto = new PretragaKnjigaDTO
            {
                Naziv = "",
                Zanr = "Horor",
                Autor = "",
                Dostupno = true
            };

            var result = await _controller.PretraziKnjige(dto);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
            var bad = result as BadRequestObjectResult;
            Assert.That(bad!.Value!.ToString(), Does.Contain("nema dostupnih"));
        }

        [Test(Description = "PretraziKnjige vraća BadRequest kada kontekst baze podataka nije validan")]
        public async Task PretraziKnjige_ContextThrows_ReturnsBadRequest()
        {
            var brokenController = new KnjigaController(null!);

            var dto = new PretragaKnjigaDTO
            {
                Naziv = "Derviš"
            };

            var result = await brokenController.PretraziKnjige(dto);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ----------------- BrojDostupnihPrimeraka -----------------

        [Test(Description = "BrojDostupnihPrimeraka vraća broj dostupnih primeraka za postojeću knjigu")]
        public async Task BrojDostupnihPrimeraka_ValidISBN_ReturnsCorrectCount()
        {
            string isbn = "9788617181035";

            var result = await _controller.BrojDostupnihPrimeraka(isbn) as OkObjectResult;
            Assert.That(result, Is.Not.Null);

            var brojProp = result!.Value!.GetType().GetProperty("BrojDostupnihPrimeraka");
            Assert.That(brojProp, Is.Not.Null);

            var broj = (int)brojProp!.GetValue(result.Value)!;
            Assert.That(broj, Is.EqualTo(1));

        }

        [Test(Description = "BrojDostupnihPrimeraka vraća NotFound kada knjiga sa datim ISBN-om ne postoji")]
        public async Task BrojDostupnihPrimeraka_NonExistentISBN_ReturnsNotFound()
        {
            string isbn = "0000000000";

            var result = await _controller.BrojDostupnihPrimeraka(isbn);

            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
            var notFound = result as NotFoundObjectResult;
            Assert.That(notFound!.Value!.ToString(), Does.Contain("ne postoji"));
        }

        [Test(Description = "BrojDostupnihPrimeraka vraća BadRequest kada kontekst baze nije validan")]
        public async Task BrojDostupnihPrimeraka_ContextThrows_ReturnsBadRequest()
        {
            var brokenController = new KnjigaController(null!);
            string isbn = "9788617181035";

            var result = await brokenController.BrojDostupnihPrimeraka(isbn);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ----------------- DodajKnjigu -----------------

        [Test(Description = "DodajKnjigu uspešno dodaje novu knjigu kada su svi podaci validni")]
        public async Task DodajKnjigu_ValidDTO_ReturnsOk()
        {
            var dto = new DodavanjeKnjigaDTO
            {
                Naziv = "Test Knjiga",
                ISBN = "1234567890",
                GodinaIzdavanja = 2020,
                Jezik = "Srpski",
                ZanrNaziv = "Drama",
                AutorIme = "Ivo Andrić",
                BrojStrana = 150,
                Izdavac = "Prosveta",
                Opis = "Opis test knjige",
                SlikaUrl = null
            };

            var result = await _controller.DodajKnjigu(dto) as OkObjectResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Value!.GetType().GetProperty("Poruka")!.GetValue(result.Value)!.ToString(),
                Is.EqualTo("Knjiga je uspešno dodata!"));
        }

        [Test(Description = "DodajKnjigu vraća BadRequest kada ISBN već postoji u bazi")]
        public async Task DodajKnjigu_ExistingISBN_ReturnsBadRequest()
        {
            var dto = new DodavanjeKnjigaDTO
            {
                Naziv = "Test", 
                ISBN = "9788617181035",
                GodinaIzdavanja = 1945,
                Jezik = "Srpski",
                ZanrNaziv = "Drama",
                AutorIme = "Ivo Andrić"
            };

            var result = await _controller.DodajKnjigu(dto) as BadRequestObjectResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Value!.ToString(), Does.Contain("već postoji"));
        }

        [Test(Description = "DodajKnjigu vraća BadRequest kada je required polje null")]
        public async Task DodajKnjigu_NullNaziv_ReturnsBadRequest()
        {
            var dto = new DodavanjeKnjigaDTO
            {
                Naziv = null,                  
                ISBN = "1234567890",
                GodinaIzdavanja = 2020,
                Jezik = "Srpski",
                ZanrNaziv = "Drama",
                AutorIme = "Ivo Andrić"
            };

            var result = await _controller.DodajKnjigu(dto) as BadRequestObjectResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Value!.ToString(), Does.Contain("Naziv knjige je obavezan"));
        }

        // ----------------- PromeniKnjigu -----------------

        [Test(Description = "PromeniKnjigu uspešno ažurira knjigu kada su svi podaci validni")]
        public async Task PromeniKnjigu_ValidData_ReturnsOk()
        {
            var stariIsbn = "9788617181035"; 
            var dto = new KnjigaDTO
            {
                Naziv = "Na Drini ćuprija - Izmenjeno",
                ISBN = "9788617181035",
                GodinaIzdavanja = 1946,
                Jezik = "Srpski",
                Izdavac = "Prosveta",
                Opis = "Izmenjeni opis",
                BrojStrana = 320,
                ZanrNaziv = "Istorijski roman",
                AutorIme = "Ivo Andrić",
                SlikaUrl = null 
            };

            var result = await _controller.PromeniKnjigu(stariIsbn, dto) as OkObjectResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Value!.ToString(), Does.Contain("Knjiga uspešno ažurirana"));
        }

        [Test(Description = "PromeniKnjigu vraća NotFound kada knjiga sa datim ISBN-om ne postoji")]
        public async Task PromeniKnjigu_InvalidISBN_ReturnsNotFound()
        {
            var stariIsbn = "0000000000"; 
            var dto = new KnjigaDTO
            {
                Naziv = "Nepostojeća knjiga",
                ISBN = "1111111111",
                GodinaIzdavanja = 2000,
                Jezik = "Srpski",
                ZanrNaziv = "Drama",
                AutorIme = "Ivo Andrić"
            };

            var result = await _controller.PromeniKnjigu(stariIsbn, dto);

            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
            var notFound = result as NotFoundObjectResult;
            Assert.That(notFound!.Value!.ToString(), Does.Contain("ne postoji"));
        }

        [Test(Description = "PromeniKnjigu vraća BadRequest kada uneti autor ne postoji u bazi")]
        public async Task PromeniKnjigu_NonExistingAuthor_ReturnsBadRequest()
        {
            var stariIsbn = "9788617181035";

            var dto = new KnjigaDTO
            {
                Naziv = "Na Drini ćuprija",
                ISBN = "9788617181035",
                GodinaIzdavanja = 1945,
                Jezik = "Srpski",
                ZanrNaziv = "Istorijski roman",
                AutorIme = "Nepostojeći Autor" 
            };

            var result = await _controller.PromeniKnjigu(stariIsbn, dto);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());

            var badRequest = result as BadRequestObjectResult;

            Assert.That(badRequest!.Value!.ToString(), Does.Contain("Nepostojeći Autor"));
        }

        // ----------------- PromeniSliku -----------------

        [Test(Description = "PromeniSliku vraća NotFound kada knjiga sa datim ID-om ne postoji")]
        public async Task PromeniSliku_NonExistingBook_ReturnsNotFound()
        {
            int nepostojeciId = 9999;
            IFormFile slika = new FormFile(new MemoryStream(new byte[1]), 0, 1, "Data", "test.jpg");

            var result = await _controller.PromeniSliku(nepostojeciId, slika);

            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
            var notFound = result as NotFoundObjectResult;
            Assert.That(notFound!.Value!.ToString(), Does.Contain("Knjiga ne postoji"));
        }

        [Test(Description = "PromeniSliku vraća BadRequest kada slika nije poslata ili je prazna")]
        public async Task PromeniSliku_NullOrEmptyFile_ReturnsBadRequest()
        {
            int validId = 1; 

            IFormFile? slika = null;

            var resultNull = await _controller.PromeniSliku(validId, slika!);
            Assert.That(resultNull, Is.TypeOf<BadRequestObjectResult>());
            Assert.That((resultNull as BadRequestObjectResult)!.Value!.ToString(), Does.Contain("Slika nije poslata"));

            var praznaSlika = new FormFile(new MemoryStream(), 0, 0, "Data", "empty.jpg");
            var resultEmpty = await _controller.PromeniSliku(validId, praznaSlika);
            Assert.That(resultEmpty, Is.TypeOf<BadRequestObjectResult>());
            Assert.That((resultEmpty as BadRequestObjectResult)!.Value!.ToString(), Does.Contain("Slika nije poslata"));
        }

        [Test(Description = "PromeniSliku vraća BadRequest kada format slike nije dozvoljen")]
        public async Task PromeniSliku_InvalidFileExtension_ReturnsBadRequest()
        {
            int validId = 1; 

            var nevalidnaSlika = new FormFile(new MemoryStream(new byte[1]), 0, 1, "Data", "test.txt");

            var result = await _controller.PromeniSliku(validId, nevalidnaSlika);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
            Assert.That((result as BadRequestObjectResult)!.Value!.ToString(), Does.Contain("Nedozvoljen format slike"));
        }

        // ----------------- IzbrisiKnjigu -----------------

        [Test(Description = "IzbrisiKnjigu vraća BadRequest kada je ISBN null ili prazan")]
        public async Task IzbrisiKnjigu_NullOrEmptyISBN_ReturnsBadRequest()
        {
            string isbn = null!;
            var resultNull = await _controller.IzbrisiKnjigu(isbn);
            Assert.That(resultNull, Is.TypeOf<BadRequestObjectResult>());
            Assert.That((resultNull as BadRequestObjectResult)!.Value!.ToString(), Does.Contain("ISBN nije ispravan"));

            isbn = "";
            var resultEmpty = await _controller.IzbrisiKnjigu(isbn);
            Assert.That(resultEmpty, Is.TypeOf<BadRequestObjectResult>());
            Assert.That((resultEmpty as BadRequestObjectResult)!.Value!.ToString(), Does.Contain("ISBN nije ispravan"));
        }

        [Test(Description = "IzbrisiKnjigu vraća NotFound kada knjiga sa datim ISBN-om ne postoji")]
        public async Task IzbrisiKnjigu_NonExistingISBN_ReturnsNotFound()
        {
            string isbn = "9999999999999"; 
            var result = await _controller.IzbrisiKnjigu(isbn);

            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
            Assert.That((result as NotFoundObjectResult)!.Value!.ToString(), Does.Contain("ne postoji"));
        }

        [Test(Description = "IzbrisiKnjigu vraća BadRequest kada knjiga ima postojeće primerke")]
        public async Task IzbrisiKnjigu_BookHasCopies_ReturnsBadRequest()
        {

            string isbn = "9788617181035"; 
            var result = await _controller.IzbrisiKnjigu(isbn);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
            Assert.That((result as BadRequestObjectResult)!.Value!.ToString(), Does.Contain("ne može biti obrisana jer postoje primerci"));
        }

    }
}