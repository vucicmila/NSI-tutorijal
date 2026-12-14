using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using BibliotekaWebApp.Controllers;
using DTO;
using Models;

namespace BibliotekaWebAppTests.Controllers
{
    [TestFixture]
    public class AutorControllerTests
    {
        private BibliotekaContext _context = null!;
        private AutorController _controller = null!;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<BibliotekaContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new BibliotekaContext(options);

            _context.Autori.AddRange(
                new Autor { ImePrezime = "Ivo Andrić", DatumRodjenja = new DateTime(1892, 10, 9), DrzavaRodjenja = "Bosna i Hercegovina" },
                new Autor { ImePrezime = "Danilo Kiš", DatumRodjenja = new DateTime(1935, 2, 22), DrzavaRodjenja = "Srbija" },
                new Autor { ImePrezime = "Miloš Crnjanski", DatumRodjenja = new DateTime(1893, 10, 26), DrzavaRodjenja = "Srbija" }
            );
            _context.SaveChanges();

            _controller = new AutorController(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        private static object GetProp(object obj, string propName)
        {
            return obj.GetType().GetProperty(propName)!.GetValue(obj)!;
        }

        // ------------------- PreuzmiSveAutore -------------------

        [Test(Description = "Vraća sve autore iz baze")]
        public async Task PreuzmiSveAutore_VratiSveAutore_ReturnsAllAuthors()
        {
            var result = await _controller.PreuzmiSveAutore();
            Assert.That(result, Is.TypeOf<OkObjectResult>());
            var ok = result as OkObjectResult;
            var lista = ok!.Value as System.Collections.IEnumerable;
            CollectionAssert.IsNotEmpty(lista);
            Assert.That(lista!.Cast<object>().Count(), Is.EqualTo(3));
        }

        [Test(Description = "Autori su sortirani po imenu")]
        public async Task PreuzmiSveAutore_AutoriSortiraniPoImenu_ReturnsSortedAuthors()
        {
            var result = await _controller.PreuzmiSveAutore();
            var ok = result as OkObjectResult;
            var lista = (ok!.Value as System.Collections.IEnumerable)!.Cast<object>()
                .Select(a => (string)GetProp(a, "ImePrezime")).ToList();

            var sorted = lista.OrderBy(n => n).ToList();
            CollectionAssert.AreEqual(sorted, lista);
        }

        [Test(Description = "Svaki autor ima ispravna polja")]
        public async Task PreuzmiSveAutore_PoljaIspravna_ReturnsCorrectProperties()
        {
            var result = await _controller.PreuzmiSveAutore();
            var ok = result as OkObjectResult;
            var prvi = (ok!.Value as System.Collections.IEnumerable)!.Cast<object>().First();

            Assert.That(GetProp(prvi, "ImePrezime"), Is.TypeOf<string>());
            Assert.That(GetProp(prvi, "DatumRodjenja"), Is.TypeOf<DateTime>());
            Assert.That(GetProp(prvi, "DrzavaRodjenja"), Is.TypeOf<string>());
        }

        // ------------------- PreuzmiAutora -------------------

        [Test(Description = "Vraća autore koji odgovaraju pretrazi")]
        public async Task PreuzmiAutora_PostojećiAutor_ReturnsMatches()
        {
            var result = await _controller.PreuzmiAutora("Kiš");
            var ok = result as OkObjectResult;
            var lista = (ok!.Value as System.Collections.IEnumerable)!.Cast<object>()
                .Select(a => (string)GetProp(a, "ImePrezime")).ToList();
            CollectionAssert.Contains(lista, "Danilo Kiš");
        }

        [Test(Description = "Vraća praznu listu kada autor ne postoji")]
        public async Task PreuzmiAutora_NepostojećiAutor_ReturnsEmptyList()
        {
            var result = await _controller.PreuzmiAutora("NePostoji");
            var ok = result as OkObjectResult;
            var lista = (ok!.Value as System.Collections.IEnumerable)!.Cast<object>();
            CollectionAssert.IsEmpty(lista);
        }

        [Test(Description = "Vraća BadRequest kada je naziv nevalidan")]
        public async Task PreuzmiAutora_NevalidanNaziv_ReturnsBadRequest()
        {
            var result = await _controller.PreuzmiAutora("");
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());

            result = await _controller.PreuzmiAutora(new string('a', 101));
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ------------------- DodajAutora -------------------

        [Test(Description = "Uspešno dodaje novog autora")]
        public async Task DodajAutora_ValidanAutor_ReturnsOk()
        {
            var dto = new AutorDTO
            {
                ImePrezime = "Branko Ćopić",
                DatumRodjenja = new DateTime(1915, 1, 1),
                DrzavaRodjenja = "Bosna i Hercegovina"
            };

            var result = await _controller.DodajAutora(dto);
            Assert.That(result, Is.TypeOf<OkObjectResult>());
            Assert.That(_context.Autori.Count(), Is.EqualTo(4));
        }

        [Test(Description = "Vraća BadRequest kada autor već postoji")]
        public async Task DodajAutora_PostojećiAutor_ReturnsBadRequest()
        {
            var dto = new AutorDTO { ImePrezime = "Danilo Kiš", DatumRodjenja = new DateTime(1935, 2, 22), DrzavaRodjenja = "Srbija" };
            var result = await _controller.DodajAutora(dto);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test(Description = "Vraća BadRequest kada je datum rođenja nevalidan")]
        public async Task DodajAutora_NevalidanDatum_ReturnsBadRequest()
        {
            var dto = new AutorDTO { ImePrezime = "Test Autor", DatumRodjenja = DateTime.Now.AddDays(1), DrzavaRodjenja = "Srbija" };
            var result = await _controller.DodajAutora(dto);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ------------------- PromeniAutora -------------------

        [Test(Description = "Uspešno menja podatke o autoru")]
        public async Task PromeniAutora_ValidanAutor_ReturnsOk()
        {
            var dto = new AutorDTO
            {
                ImePrezime = "Danilo Kiš",
                DrzavaRodjenja = "SFRJ",
                DatumRodjenja = new DateTime(1935, 2, 22)
            };
            var result = await _controller.PromeniAutora("Danilo Kiš", dto);
            Assert.That(result, Is.TypeOf<OkObjectResult>());
            var autor = await _context.Autori.FirstAsync(a => a.ImePrezime == "Danilo Kiš");
            Assert.That(autor.DrzavaRodjenja, Is.EqualTo("SFRJ"));
        }

        [Test(Description = "Vraća BadRequest kada je uneto nevalidno ime")]
        public async Task PromeniAutora_NevalidnoIme_ReturnsBadRequest()
        {
            var dto = new AutorDTO { ImePrezime = "Test" };
            var result = await _controller.PromeniAutora("", dto);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test(Description = "Vraća BadRequest kada novo ime već postoji")]
        public async Task PromeniAutora_PostojećeIme_ReturnsBadRequest()
        {
            var dto = new AutorDTO { ImePrezime = "Miloš Crnjanski" };
            var result = await _controller.PromeniAutora("Danilo Kiš", dto);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ------------------- IzbrisiAutora -------------------

        [Test(Description = "Uspešno briše postojećeg autora")]
        public async Task IzbrisiAutora_PostojećiAutor_ReturnsOk()
        {
            var result = await _controller.IzbrisiAutora("Ivo Andrić");
            Assert.That(result, Is.TypeOf<OkObjectResult>());
            Assert.That(_context.Autori.Any(a => a.ImePrezime == "Ivo Andrić"), Is.False);
        }

        [Test(Description = "Vraća BadRequest kada autor ne postoji")]
        public async Task IzbrisiAutora_NepostojećiAutor_ReturnsBadRequest()
        {
            var result = await _controller.IzbrisiAutora("NePostoji");
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test(Description = "Vraća BadRequest kada je ime autora nevalidno")]
        public async Task IzbrisiAutora_NevalidnoIme_ReturnsBadRequest()
        {
            var result = await _controller.IzbrisiAutora("");
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }
    }
}
