using System;
using System.Linq;
using System.Threading.Tasks;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using NUnit.Framework;
using BibliotekaWebApp.Controllers;

namespace BibliotekaWebAppTests.Controlers
{

    
    [TestFixture]
    public class ZanrControllerTests
    {

        private static object GetProp(object obj, string propName)
        {
            return obj.GetType().GetProperty(propName)!.GetValue(obj)!;
        }

        private BibliotekaContext _context = null!;
        private ZanrController _controller = null!;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<BibliotekaContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new BibliotekaContext(options);

            _context.Zanrovi.AddRange(
                new Zanr { Naziv = "Drama" },
                new Zanr { Naziv = "Triler" },
                new Zanr { Naziv = "Fantastika" }
            );
            _context.SaveChanges();

            _controller = new ZanrController(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        // ------------------- PreuzmiZanrove -------------------

        [Test(Description = "PreuzmiZanrove vraća listu žanrova sortiranu po nazivu")]
        public async Task PreuzmiZanrove_VracaSortiraneZanrove()
        {
            var result = await _controller.PreuzmiZanrove();

            Assert.That(result, Is.TypeOf<OkObjectResult>(), "Očekuje se OkObjectResult");

            var ok = result as OkObjectResult;
            Assert.That(ok!.Value, Is.Not.Null);

            var lista = ok.Value as System.Collections.IEnumerable;
            CollectionAssert.IsNotEmpty(lista!, "Lista žanrova ne sme biti prazna");

            var nazivi = lista!
                .Cast<object>()
                .Select(z => (string)GetProp(z, "Naziv"))
                .ToList();

            CollectionAssert.AreEqual(nazivi.OrderBy(n => n).ToList(), nazivi,
                "Žanrovi moraju biti sortirani po nazivu");
        }

        [Test(Description = "PreuzmiZanrove vraća tačan broj žanrova")]
        public async Task PreuzmiZanrove_VracaTacanBroj()
        {
            var result = await _controller.PreuzmiZanrove();
            var ok = result as OkObjectResult;

            var lista = ok!.Value as System.Collections.IEnumerable;
            var count = lista!.Cast<object>().Count();

            Assert.That(count, Is.EqualTo(3), "Broj žanrova mora biti 3");
        }

        [Test(Description = "PreuzmiZanrove vraća objekte sa poljima Id i Naziv")]
        public async Task PreuzmiZanrove_TipVracenihObjekata()
        {
            var result = await _controller.PreuzmiZanrove();
            var ok = result as OkObjectResult;

            var prvi = (ok!.Value as System.Collections.IEnumerable)!.Cast<object>().First();

            var id = GetProp(prvi, "Id");
            var naziv = GetProp(prvi, "Naziv");

            Assert.That(id, Is.TypeOf<int>(), "Id mora biti int");
            Assert.That((int)id, Is.GreaterThan(0), "Id mora biti veći od 0");

            Assert.That(naziv, Is.TypeOf<string>(), "Naziv mora biti string");
            Assert.That((string)naziv, Is.Not.Empty, "Naziv ne sme biti prazan string");
        }

        // ------------------- PreuzmiZanrPoNazivu -------------------

        [Test(Description = "PreuzmiZanrPoNazivu vraća listu žanrova koji sadrže dati naziv")]
        public async Task PreuzmiZanrPoNazivu_VracaPodudaranja()
        {
            var result = await _controller.PreuzmiZanrPoNazivu("ra"); 

            Assert.That(result, Is.TypeOf<OkObjectResult>(), "Očekuje se OkObjectResult");

            var ok = result as OkObjectResult;
            var lista = ok!.Value as System.Collections.IEnumerable;

            CollectionAssert.IsNotEmpty(lista!, "Lista ne sme biti prazna");

            var nazivi = lista!.Cast<object>().Select(z => (string)GetProp(z, "Naziv")).ToList();
            StringAssert.Contains("Drama", string.Join(",", nazivi), "Lista mora sadržati žanr Drama");
        }

        [Test(Description = "PreuzmiZanrPoNazivu vraća poruku kada nema podudaranja")]
        public async Task PreuzmiZanrPoNazivu_VracaPorukuKadaNemaPodudaranja()
        {
            var result = await _controller.PreuzmiZanrPoNazivu("NePostoji");

            Assert.That(result, Is.TypeOf<OkObjectResult>(), "Očekuje se OkObjectResult");

            var ok = result as OkObjectResult;
            var poruka = ok!.Value as string;

            StringAssert.Contains("Nema žanrova", poruka, "Poruka treba da kaže da nema podudaranja");
        }

        [Test(Description = "PreuzmiZanrPoNazivu vraća BadRequest za nevalidan naziv")]
        public async Task PreuzmiZanrPoNazivu_VracaBadRequestZaNevalidanNaziv()
        {
            var result = await _controller.PreuzmiZanrPoNazivu(""); 

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>(), "Prazan naziv treba vratiti BadRequest");

            result = await _controller.PreuzmiZanrPoNazivu(new string('a', 51)); 
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>(), "Predugačak naziv treba vratiti BadRequest");
        }

        // ------------------- DodajZanr -------------------

        [Test(Description = "Dodavanje novog žanra uspešno povećava broj zapisa")]
        public async Task DodajZanr_DodajeNoviZanr()
        {
            var dto = new DodavanjeZanraDTO { Naziv = "Horor" };

            var result = await _controller.DodajZanr(dto);

            Assert.That(result, Is.TypeOf<OkObjectResult>());
            Assert.That(_context.Zanrovi.Count(), Is.EqualTo(4));
        }

        [Test(Description = "Dodavanje postojećeg žanra vraća BadRequest")]
        public async Task DodajZanr_Duplikat_VracaBadRequest()
        {
            var dto = new DodavanjeZanraDTO { Naziv = "Drama" };

            var result = await _controller.DodajZanr(dto);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
            StringAssert.Contains("postoji", (result as BadRequestObjectResult)!.Value!.ToString());
        }

        [Test(Description = "Dodavanje nevalidnog žanra vraća grešku")]
        public async Task DodajZanr_NevalidanNaziv()
        {
            var dto = new DodavanjeZanraDTO { Naziv = "" };

            var result = await _controller.DodajZanr(dto);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ------------------- PromeniZanr -------------------

        [Test(Description = "Promena naziva žanra uspešno menja naziv")]
        public async Task PromeniZanr_UspesnaIzmena()
        {
            var dto = new ZanrDTO { StariNaziv = "Drama", NoviNaziv = "DramaNova" };

            var result = await _controller.PromeniZanr(dto);

            Assert.That(result, Is.TypeOf<OkObjectResult>(), "Očekuje se OkObjectResult");

            var ok = result as OkObjectResult;
            var izmenjeni = GetProp(ok!.Value!, "Naziv");

            Assert.That((string)izmenjeni, Is.EqualTo("DramaNova"), "Naziv žanra treba biti izmenjen");
            Assert.That(_context.Zanrovi.Any(z => z.Naziv == "DramaNova"), Is.True, "Baza treba da sadrži novi naziv");
        }

        [Test(Description = "Promena u naziv koji već postoji vraća BadRequest")]
        public async Task PromeniZanr_PromenaUPostojeciNaziv()
        {
            var dto = new ZanrDTO { StariNaziv = "Drama", NoviNaziv = "Triler" };

            var result = await _controller.PromeniZanr(dto);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>(), "Očekuje se BadRequest zbog duplikata");
            StringAssert.Contains("postoji", (result as BadRequestObjectResult)!.Value!.ToString());
        }

        [Test(Description = "Promena žanra sa nevalidnim nazivom vraća BadRequest")]
        public async Task PromeniZanr_NevalidanNaziv()
        {
            var dto = new ZanrDTO { StariNaziv = "Drama", NoviNaziv = "" };

            var result = await _controller.PromeniZanr(dto);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>(), "Nevalidan naziv treba vratiti BadRequest");

            dto = new ZanrDTO { StariNaziv = "", NoviNaziv = "NekiNaziv" };
            result = await _controller.PromeniZanr(dto);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>(), "Prazan stari naziv treba vratiti BadRequest");
        }

        // ------------------- IzbrisiZanr -------------------

        [Test(Description = "Brisanje postojećeg žanra uklanja zapis iz baze")]
        public async Task IzbrisiZanr_BrisePostojeciZanr()
        {
            var result = await _controller.IzbrisiZanr("Drama");

            Assert.That(result, Is.TypeOf<OkObjectResult>());
            Assert.That(_context.Zanrovi.Any(z => z.Naziv == "Drama"), Is.False);
        }

        [Test(Description = "Brisanje nepostojećeg žanra vraća grešku")]
        public async Task IzbrisiZanr_NepostojeciZanr()
        {
            var result = await _controller.IzbrisiZanr("NePostoji");

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test(Description = "Brisanje sa nevalidnim nazivom vraća BadRequest")]
        public async Task IzbrisiZanr_NevalidanNaziv()
        {
            var result = await _controller.IzbrisiZanr("");

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }



    }
}
