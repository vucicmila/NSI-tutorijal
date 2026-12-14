using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using BibliotekaWebApp.Controllers;
using Models;
using DTO;
using BibliotekaWebApp.Utils;

namespace BibliotekaWebAppTests.Controllers
{
    [TestFixture]
    public class BibliotekarControllerTests
    {

        private static object GetProp(object obj, string propName)
        {
            return obj.GetType().GetProperty(propName)!.GetValue(obj)!;
        }

        private static T GetValueFromActionResult<T>(ActionResult<T> result)
        {
            if (result.Result is OkObjectResult ok)
                return (T)ok.Value!; 

            if (result.Value != null)
                return result.Value;

            throw new InvalidOperationException("Nije moguće dobiti vrednost iz ActionResult");
        }


        private BibliotekaContext _context = null!;
        private BibliotekarController _controller = null!;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<BibliotekaContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new BibliotekaContext(options);

            _context.Bibliotekari.Add(new Bibliotekar
            {
                ID = 1,
                JBR = 1234,
                ImePrezime = "Marko Marković",
                JMBG = "0101990123456",
                DatumRodjenja = DateTime.Now.AddYears(-30),
                Pol = "M",
                Grad = "Novi Sad",
                Adresa = "Ulica 1",
                DatumZaposljenja = DateTime.Now.AddYears(-5),
                TrenutnoZaposljen = "Da",
                Plata = 500,
                Telefon = "061234567",
                Email = "marko@test.com",
                Lozinka = AesEncryption.Encrypt("lozinka")
            });

            _context.Bibliotekari.Add(new Bibliotekar
            {
                ID = 2,
                JBR = 2345,
                ImePrezime = "Ana Anić",
                JMBG = "0202990123456",
                DatumRodjenja = DateTime.Now.AddYears(-25),
                Pol = "Ž",
                Grad = "Beograd",
                Adresa = "Ulica 2",
                DatumZaposljenja = DateTime.Now.AddYears(-3),
                TrenutnoZaposljen = "Da",
                Plata = 600,
                Telefon = "062345678",
                Email = "ana@test.com",
                Lozinka = AesEncryption.Encrypt("1234")
            });

            _context.SaveChanges();

            _controller = new BibliotekarController(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        // ---------------- PreuzmiBibliotekare ----------------

        [Test, Description("Treba da vrati listu svih bibliotekara iz baze")]
        public async Task PreuzmiBibliotekare_ReturnsAllBibliotekari()
        {
            var result = await _controller.PreuzmiBibliotekare();
            Assert.That(result, Is.TypeOf<OkObjectResult>());
            var ok = result as OkObjectResult;
            var list = ok!.Value as System.Collections.Generic.List<Bibliotekar>;
            Assert.AreEqual(2, list!.Count);
        }

        [Test, Description("Ako nema bibliotekara u bazi, treba da vrati praznu listu")]
        public async Task PreuzmiBibliotekare_EmptyDatabase_ReturnsEmptyList()
        {
            _context.Bibliotekari.RemoveRange(_context.Bibliotekari);
            await _context.SaveChangesAsync();

            var result = await _controller.PreuzmiBibliotekare();
            Assert.That(result, Is.TypeOf<OkObjectResult>());
            var ok = result as OkObjectResult;
            var list = ok!.Value as System.Collections.Generic.List<Bibliotekar>;
            Assert.AreEqual(0, list!.Count);
        }

        [Test, Description("Ako dođe do greške u kontekstu, treba da vrati BadRequest")]
        public async Task PreuzmiBibliotekare_ContextThrows_ReturnsBadRequest()
        {
            var brokenController = new BibliotekarController(null!);

            var result = await brokenController.PreuzmiBibliotekare();

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ---------------- PreuzmiBibliotekara ----------------

        [Test, Description("Treba da vrati bibliotekara za validan JBR")]
        public async Task PreuzmiBibliotekara_ValidJBR_ReturnsBibliotekar()
        {
            var result = await _controller.PreuzmiBibliotekara(1234);
            Assert.That(result, Is.TypeOf<OkObjectResult>());
            var ok = result as OkObjectResult;
            var bibliotekar = ok!.Value as Bibliotekar;
            Assert.AreEqual("Marko Marković", bibliotekar!.ImePrezime);
        }

        [Test, Description("Ako ne postoji bibliotekar sa datim JBR, treba da vrati BadRequest")]
        public async Task PreuzmiBibliotekara_NePostoji_ReturnsBadRequest()
        {
            var result = await _controller.PreuzmiBibliotekara(9999);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test, Description("Ako se prosledi nevalidan JBR, treba da vrati BadRequest")]
        public async Task PreuzmiBibliotekara_InvalidJBR_ReturnsBadRequest()
        {
            var result = await _controller.PreuzmiBibliotekara(0);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ---------------- GetNajveciJBR ----------------

        [Test, Description("Treba da vrati najveći JBR iz baze")]
        public async Task GetNajveciJBR_ReturnsMaxJBR()
        {
            var result = await _controller.GetNajveciJBR();

            int najveci = GetValueFromActionResult<int>(result);

            Assert.That(najveci, Is.EqualTo(2345));
        }


        [Test, Description("Ako nema bibliotekara u bazi, treba da vrati 1000 kao podrazumevani JBR")]
        public async Task GetNajveciJBR_EmptyDatabase_Returns1000()
        {
            _context.Bibliotekari.RemoveRange(_context.Bibliotekari);
            await _context.SaveChangesAsync();

            var result = await _controller.GetNajveciJBR();

            var ok = result.Result as OkObjectResult;
            Assert.That((int)ok!.Value!, Is.EqualTo(1000));
        }

        [Test, Description("Ako dođe do greške u kontekstu, treba da vrati BadRequest")]
        public async Task GetNajveciJBR_ContextThrows_ReturnsBadRequest()
        {
            var brokenController = new BibliotekarController(null!);

            var result = await brokenController.GetNajveciJBR();


            Assert.That(result.Result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ---------------- ProveriBibliotekara ----------------

        [Test, Description("Treba da vrati Ok ako su JBR i lozinka ispravni")]
        public async Task ProveriBibliotekara_CorrectLogin_ReturnsOk()
        {
            var dto = new LoginBibliotekarDTO { JBR = 1234, Lozinka = "lozinka" };
            var result = await _controller.ProveriBibliotekara(dto);

            Assert.That(result, Is.TypeOf<OkObjectResult>());
            var ok = result as OkObjectResult;

            var imePrezime = GetProp(ok!.Value!, "ImePrezime");
            Assert.AreEqual("Marko Marković", imePrezime);
        }

        [Test, Description("Ako je lozinka pogrešna, treba da vrati BadRequest")]
        public async Task ProveriBibliotekara_WrongPassword_ReturnsBadRequest()
        {
            var dto = new LoginBibliotekarDTO { JBR = 1234, Lozinka = "pogresno" };
            var result = await _controller.ProveriBibliotekara(dto);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test, Description("Ako je JBR nevalidan, treba da vrati BadRequest")]
        public async Task ProveriBibliotekara_InvalidJBR_ReturnsBadRequest()
        {
            var dto = new LoginBibliotekarDTO { JBR = 0, Lozinka = "lozinka" };
            var result = await _controller.ProveriBibliotekara(dto);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ---------------- PreuzmiLozinku ----------------

        [Test, Description("Treba da vrati dekriptovanu lozinku za validan JBR")]
        public async Task PreuzmiLozinku_Success()
        {
            var result = await _controller.PreuzmiLozinku(1234);
            Assert.That(result, Is.TypeOf<OkObjectResult>());
            
            var ok = result as OkObjectResult;

            var lozinka = GetProp(ok!.Value!, "lozinka");
            Assert.AreEqual("lozinka", lozinka);
        }

        [Test, Description("Ako ne postoji bibliotekar sa datim JBR, treba da vrati BadRequest")]
        public async Task PreuzmiLozinku_NePostoji_ReturnsBadRequest()
        {
            var result = await _controller.PreuzmiLozinku(9999);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test, Description("Ako je prosleđeni JBR nevalidan (npr. 0), treba da vrati BadRequest")]
        public async Task PreuzmiLozinku_InvalidJBR_ReturnsBadRequest()
        {
            var result = await _controller.PreuzmiLozinku(0);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ---------------- DodajBibliotekara ----------------

        [Test, Description("Treba da uspešno doda novog bibliotekara sa validnim podacima")]
        public async Task DodajBibliotekara_Success()
        {
            var novi = new Bibliotekar
            {
                JBR = 2340,
                ImePrezime = "Mara Anić",
                JMBG = "0202990123499",
                DatumRodjenja = DateTime.Now.AddYears(-25),
                Pol = "Ž",
                Grad = "Beograd",
                Adresa = "Ulica 2",
                DatumZaposljenja = DateTime.Now.AddYears(-3),
                TrenutnoZaposljen = "Da",
                Plata = 600,
                Telefon = "065345678",
                Email = "mara@test.com",
                Lozinka = "1234"
            };

            var result = await _controller.DodajBibliotekara(novi);
            Assert.That(result, Is.TypeOf<OkObjectResult>());
        }

        [Test, Description("Ako je ime prazno ili nevalidno, treba da vrati BadRequest")]
        public async Task DodajBibliotekara_NevalidnoIme_ReturnsBadRequest()
        {
            var novi = new Bibliotekar
            {
                JBR = 2346,
                ImePrezime = "", 
                JMBG = "0303990123456",
                DatumRodjenja = DateTime.Now.AddYears(-20),
                Pol = "Ž",
                Grad = "Beograd",
                Adresa = "Ulica 3",
                DatumZaposljenja = DateTime.Now.AddYears(-2),
                TrenutnoZaposljen = "Da",
                Plata = 500,
                Telefon = "062345679",
                Email = "nevalidno@test.com",
                Lozinka = "123"
            };

            var result = await _controller.DodajBibliotekara(novi);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test, Description("Ako JBR već postoji u bazi, treba da vrati BadRequest")]
        public async Task DodajBibliotekara_DuplicateJBR_ReturnsBadRequest()
        {
            var novi = new Bibliotekar
            {
                JBR = 1234, 
                ImePrezime = "Test Test",
                JMBG = "0404990123456",
                DatumRodjenja = DateTime.Now.AddYears(-20),
                Pol = "M",
                Grad = "Novi Sad",
                Adresa = "Ulica 4",
                DatumZaposljenja = DateTime.Now.AddYears(-1),
                TrenutnoZaposljen = "Da",
                Plata = 400,
                Telefon = "062345680",
                Email = "test@test.com",
                Lozinka = "123"
            };

            var result = await _controller.DodajBibliotekara(novi);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ---------------- PromeniBibliotekara ----------------

        [Test, Description("Treba da uspešno ažurira bibliotekara sa validnim podacima")]
        public async Task PromeniBibliotekara_Success()
        {
            var dto = new BibliotekarDTO
            {
                ImePrezime = "Marko M.",
                JMBG = "1111111111111",
                DatumRodjenja = DateTime.Now.AddYears(-30),
                Pol = "M",
                Grad = "Novi Sad",
                Adresa = "Ulica 5",
                DatumZaposljenja = DateTime.Now.AddYears(-3),
                Plata = 700,
                TrenutnoZaposljen = "Da",
                Telefon = "0536722333",
                Email = "marko@marko.com",
                Lozinka = "marko"
            };

            var result = await _controller.PromeniBibliotekara(1234, dto);
            Assert.That(result, Is.TypeOf<OkObjectResult>());
        }

        [Test, Description("Ako bibliotekar sa datim JBR ne postoji, treba da vrati BadRequest")]
        public async Task PromeniBibliotekara_NePostoji_ReturnsBadRequest()
        {
            var dto = new BibliotekarDTO { ImePrezime = "Test" };
            var result = await _controller.PromeniBibliotekara(9999, dto);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test, Description("Ako je prosleđena nevalidna plata (npr. negativna), treba da vrati BadRequest")]
        public async Task PromeniBibliotekara_NevalidnaPlata_ReturnsBadRequest()
        {
            var dto = new BibliotekarDTO { Plata = -100 };
            var result = await _controller.PromeniBibliotekara(1234, dto);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ---------------- ObrisiBibliotekara ----------------
        
        [Test, Description("Treba da uspešno obriše bibliotekara sa validnim JBR")]
        public async Task ObrisiBibliotekara_Success()
        {
            var result = await _controller.ObrisiBibliotekara(1234);
            Assert.That(result, Is.TypeOf<OkObjectResult>());
        }

        [Test, Description("Ako ne postoji bibliotekar sa datim JBR, treba da vrati BadRequest")]
        public async Task ObrisiBibliotekara_NePostoji_ReturnsBadRequest()
        {
            var result = await _controller.ObrisiBibliotekara(9999);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test, Description("Ako je prosleđeni JBR nevalidan (npr. 0), treba da vrati BadRequest")]
        public async Task ObrisiBibliotekara_InvalidJBR_ReturnsBadRequest()
        {
            var result = await _controller.ObrisiBibliotekara(0);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

    }
}
