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
    public class PrimerakControllerTests
    {
        private static object GetProp(object obj, string propName)
        {
            return obj.GetType().GetProperty(propName)!.GetValue(obj)!;
        }

        private BibliotekaContext _context = null!;
        private PrimerakController _controller = null!;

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

            k1.PrimerciKnjige.Add(new Primerak
            {
                InventarskiBroj = "1002",
                DatumNabavke = DateTime.Now.AddMonths(-12),
                Status = (int)StatusPrimerka.Dostupno
            });

            k1.PrimerciKnjige.Add(new Primerak
            {
                InventarskiBroj = "1003",
                DatumNabavke = DateTime.Now.AddMonths(-1),
                Status = (int)StatusPrimerka.Iznajmljeno
            });

            k2.PrimerciKnjige.Add(new Primerak
            {
                InventarskiBroj = "2000",
                DatumNabavke = DateTime.Now.AddMonths(-3),
                Status = (int)StatusPrimerka.Dostupno
            });

            k2.PrimerciKnjige.Add(new Primerak
            {
                InventarskiBroj = "2001",
                DatumNabavke = DateTime.Now.AddMonths(-5),
                Status = (int)StatusPrimerka.Restauracija
            });

            k3.PrimerciKnjige.Add(new Primerak
            {
                InventarskiBroj = "3000",
                DatumNabavke = DateTime.Now.AddMonths(-8),
                Status = (int)StatusPrimerka.Dostupno
            });

            k3.PrimerciKnjige.Add(new Primerak
            {
                InventarskiBroj = "3001",
                DatumNabavke = DateTime.Now.AddMonths(-10),
                Status = (int)StatusPrimerka.Restauracija
            });
            _context.Knjige.AddRange(k1, k2, k3);
            _context.SaveChanges();

            _controller = new PrimerakController(_context);
        }


        [TearDown]
        public void TearDown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    
        // ------------------- PreuzmiSvePrimerke -------------------

        [Test(Description = "PreuzmiSvePrimerke vraća sve primerke sortirane po ISBN-u knjige i inventarskom broju")]
        public async Task PreuzmiSvePrimerke_VracaSvePrimerkeSortirane_ReturnsOk()
        {
            var result = await _controller.PreuzmiSvePrimerke();

            Assert.That(result, Is.TypeOf<OkObjectResult>());

            var ok = result as OkObjectResult;
            Assert.That(ok!.Value, Is.Not.Null);

            var lista = (ok.Value as System.Collections.IEnumerable)!.Cast<object>().ToList();
            Assert.That(lista.Count, Is.GreaterThan(0));

            var parovi = lista
                .Select(p => new
                {
                    ISBN = (string)GetProp(GetProp(p, "Knjiga"), "ISBN"),
                    Inv = (string)GetProp(p, "InventarskiBroj")
                })
                .ToList();

            var sorted = parovi
                .OrderBy(x => x.ISBN)
                .ThenBy(x => x.Inv)
                .ToList();

            CollectionAssert.AreEqual(sorted, parovi);
        }

        [Test(Description = "PreuzmiSvePrimerke vraća podatke o knjizi, autoru i žanru za svaki primerak")]
        public async Task PreuzmiSvePrimerke_VracaStrukturuSaKnjigomAutoromIZanrom_ReturnsOk()
        {
            var result = await _controller.PreuzmiSvePrimerke();

            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var prvi = (ok!.Value as System.Collections.IEnumerable)!.Cast<object>().First();

            Assert.That(GetProp(prvi, "ID"), Is.TypeOf<int>());
            Assert.That(GetProp(prvi, "InventarskiBroj"), Is.TypeOf<string>());
            Assert.That(GetProp(prvi, "DatumNabavke"), Is.TypeOf<DateTime>());
            Assert.That(GetProp(prvi, "Status"), Is.TypeOf<string>());

            var knjiga = GetProp(prvi, "Knjiga");
            Assert.That(GetProp(knjiga, "ID"), Is.TypeOf<int>());
            Assert.That(GetProp(knjiga, "Naziv"), Is.TypeOf<string>());
            Assert.That(GetProp(knjiga, "ISBN"), Is.TypeOf<string>());
            Assert.That(GetProp(knjiga, "Autor"), Is.TypeOf<string>());
            Assert.That(GetProp(knjiga, "Zanr"), Is.TypeOf<string>());
        }

        [Test(Description = "PreuzmiSvePrimerke vraća poruku kada ne postoji nijedan primerak u bazi")]
        public async Task PreuzmiSvePrimerke_PraznaBaza_ReturnsPoruku()
        {
            _context.Primerci.RemoveRange(_context.Primerci);
            await _context.SaveChangesAsync();

            var result = await _controller.PreuzmiSvePrimerke();

            Assert.That(result, Is.TypeOf<OkObjectResult>());

            var ok = result as OkObjectResult;
            Assert.That(ok!.Value, Is.EqualTo("Ne postoji nijedan primerak u bazi."));
        }

        // ------------------- PreuzmiSvePrimerkeKnjige -------------------

        [Test(Description = "PreuzmiSvePrimerkeKnjige vraća sve primerke za postojeću knjigu sortirane po inventarskom broju")]
        public async Task PreuzmiSvePrimerkeKnjige_PostojecaKnjiga_VracaPrimerkeSortirane_ReturnsOk()
        {
            var isbn = "9788617181035"; 

            var result = await _controller.PreuzmiSvePrimerkeKnjige(isbn);

            Assert.That(result, Is.TypeOf<OkObjectResult>());

            var ok = result as OkObjectResult;
            var lista = (ok!.Value as System.Collections.IEnumerable)!.Cast<object>().ToList();

            Assert.That(lista.Count, Is.GreaterThan(0));

            var inventarski = lista
                .Select(p => (string)GetProp(p, "InventarskiBroj"))
                .ToList();

            var sorted = inventarski.OrderBy(x => x).ToList();
            CollectionAssert.AreEqual(sorted, inventarski);
        }

        [Test(Description = "PreuzmiSvePrimerkeKnjige vraća praznu listu kada knjiga sa datim ISBN-om ne postoji")]
        public async Task PreuzmiSvePrimerkeKnjige_NepostojecaKnjiga_VracaPraznuListu_ReturnsOk()
        {
            var isbn = "0000000000000"; 

            var result = await _controller.PreuzmiSvePrimerkeKnjige(isbn);

            Assert.That(result, Is.TypeOf<OkObjectResult>());

            var ok = result as OkObjectResult;
            var lista = (ok!.Value as System.Collections.IEnumerable)!.Cast<object>();

            CollectionAssert.IsEmpty(lista);
        }

        [Test(Description = "PreuzmiSvePrimerkeKnjige vraća BadRequest kada je ISBN prazan ili null")]
        public async Task PreuzmiSvePrimerkeKnjige_NevalidanISBN_ReturnsBadRequest()
        {
            var result = await _controller.PreuzmiSvePrimerkeKnjige("");
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());

            result = await _controller.PreuzmiSvePrimerkeKnjige("   ");
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ------------------- PreuzmiPrimerak -------------------

        [Test(Description = "PreuzmiPrimerak vraća primerak sa pripadajućom knjigom kada inventarski broj postoji")]
        public async Task PreuzmiPrimerak_PostojiInventarskiBroj_VracaPrimerak_ReturnsOk()
        {
            var inventarskiBroj = "1000"; 

            var result = await _controller.PreuzmiPrimerak(inventarskiBroj);

            Assert.That(result, Is.TypeOf<OkObjectResult>());

            var ok = result as OkObjectResult;
            Assert.That(ok!.Value, Is.Not.Null);

            var primerak = ok.Value!;

            Assert.That(GetProp(primerak, "InventarskiBroj"), Is.EqualTo(inventarskiBroj));
            Assert.That(GetProp(primerak, "DatumNabavke"), Is.TypeOf<DateTime>());

            var knjiga = GetProp(primerak, "Knjiga");
            Assert.That(knjiga, Is.Not.Null);
            Assert.That(GetProp(knjiga, "ISBN"), Is.Not.Null);
            Assert.That(GetProp(knjiga, "Autor"), Is.TypeOf<string>());
            Assert.That(GetProp(knjiga, "Zanr"), Is.TypeOf<string>());
        }

        [Test(Description = "PreuzmiPrimerak vraća OK sa null vrednošću kada primerak sa datim inventarskim brojem ne postoji")]
        public async Task PreuzmiPrimerak_NepostojeciInventarskiBroj_VracaNull_ReturnsOk()
        {
            var inventarskiBroj = "9999";

            var result = await _controller.PreuzmiPrimerak(inventarskiBroj);

            Assert.That(result, Is.TypeOf<OkObjectResult>());

            var ok = result as OkObjectResult;
            Assert.That(ok!.Value, Is.Null);
        }

        [Test(Description = "PreuzmiPrimerak vraća BadRequest kada je inventarski broj prazan ili null")]
        public async Task PreuzmiPrimerak_NevalidanInventarskiBroj_ReturnsBadRequest()
        {
            var result = await _controller.PreuzmiPrimerak("");
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());

            result = await _controller.PreuzmiPrimerak("   ");
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ------------------- GetNajveciInventarskiBroj -------------------

        [Test(Description = "GetNajveciInventarskiBroj vraća najveći inventarski broj kada u bazi postoje primerci")]
        public async Task GetNajveciInventarskiBroj_PostojePrimerci_VracaNajveci_ReturnsOk()
        {
            var actionResult = await _controller.GetNajveciInventarskiBroj();

            var ok = actionResult.Result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var najveci = (int)ok!.Value!;
            Assert.That(najveci, Is.GreaterThanOrEqualTo(1001));
        }


        [Test(Description = "GetNajveciInventarskiBroj vraća 1000 kada u bazi ne postoji nijedan validan numerički inventarski broj")]
        public async Task GetNajveciInventarskiBroj_NemaValidnihBrojeva_VracaPodrazumevani_ReturnsOk()
        {
            _context.Primerci.RemoveRange(_context.Primerci);
            _context.SaveChanges();

            var actionResult = await _controller.GetNajveciInventarskiBroj();

            var ok = actionResult.Result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var vrednost = (int)ok!.Value!;
            Assert.That(vrednost, Is.EqualTo(1000));
        }


       [Test(Description = "GetNajveciInventarskiBroj ignoriše nenumeričke inventarske brojeve i vraća najveći numerički")]
        public async Task GetNajveciInventarskiBroj_NenumericniInventarskiBrojevi_Ignorisani_ReturnsOk()
        {
            _context.Primerci.Add(new Primerak
            {
                InventarskiBroj = "AAAA",
                DatumNabavke = DateTime.Now.AddDays(-1),
                Status = (int)StatusPrimerka.Dostupno
            });

            _context.Primerci.Add(new Primerak
            {
                InventarskiBroj = "5000",
                DatumNabavke = DateTime.Now.AddDays(-1),
                Status = (int)StatusPrimerka.Dostupno
            });

            _context.SaveChanges();

            var actionResult = await _controller.GetNajveciInventarskiBroj();

            var ok = actionResult.Result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var najveci = (int)ok!.Value!;
            Assert.That(najveci, Is.EqualTo(5000));
        }

        // ------------------- DodajPrimerak -------------------

        [Test(Description = "DodajPrimerak uspešno dodaje novi primerak kada su svi podaci validni")]
        public async Task DodajPrimerak_ValidanDTO_ReturnsOk()
        {
            var dto = new DodavanjePrimerakaDTO
            {
                InventarskiBroj = "2002",
                DatumNabavke = DateTime.Now.AddDays(-5),
                URestauraciji = false,
                KnjigaISBN = "9788617181035"
            };

            var result = await _controller.DodajPrimerak(dto);

            Assert.That(result, Is.TypeOf<OkObjectResult>());
            Assert.That(_context.Primerci.Any(p => p.InventarskiBroj == "2000"), Is.True);
        }

        [Test(Description = "DodajPrimerak vraća BadRequest kada se prosledi već postojeći inventarski broj")]
        public async Task DodajPrimerak_PostojećiInventarskiBroj_ReturnsBadRequest()
        {
            var dto = new DodavanjePrimerakaDTO
            {
                InventarskiBroj = "1000",
                DatumNabavke = DateTime.Now.AddDays(-1),
                URestauraciji = false,
                KnjigaISBN = "9788617181035"
            };

            var result = await _controller.DodajPrimerak(dto);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test(Description = "DodajPrimerak vraća BadRequest kada nije prosleđeno obavezno polje InventarskiBroj")]
        public async Task DodajPrimerak_NedostajeObaveznoPolje_ReturnsBadRequest()
        {
            var dto = new DodavanjePrimerakaDTO
            {
                InventarskiBroj = null,   
                DatumNabavke = DateTime.Now.AddDays(-1),
                URestauraciji = false,
                KnjigaISBN = "9788617181035"
            };

            var result = await _controller.DodajPrimerak(dto);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ------------------- PromeniPrimerak -------------------

        [Test(Description = "PromeniPrimerak uspešno menja podatke primerka kada su svi podaci ispravni")]
        public async Task PromeniPrimerak_UspesnoMenjaPrimerak_ReturnsOk()
        {

            var dto = new PrimerakDTO
            {
                DatumNabavke = DateTime.Now.AddDays(-5),
                URestauraciji = false,
                KnjigaISBN = "9788617181059"
            };

            var result = await _controller.PromeniPrimerak("1000", dto);

            Assert.That(result, Is.TypeOf<OkObjectResult>());

            var ok = result as OkObjectResult;
            Assert.That(ok!.Value!.ToString(), Is.EqualTo("Primerak je uspešno ažuriran."));

            var izmenjeni = _context.Primerci.First(p => p.InventarskiBroj == "1000");
            Assert.That(izmenjeni.Status, Is.EqualTo((int)StatusPrimerka.Dostupno));
            Assert.That(izmenjeni.Knjiga!.ISBN, Is.EqualTo("9788617181059"));
        }
        
        [Test(Description = "PromeniPrimerak vraća BadRequest kada se prosledi ISBN knjige koja ne postoji")]
        public async Task PromeniPrimerak_KnjigaNePostoji_ReturnsBadRequest()
        {
            var dto = new PrimerakDTO
            {
                DatumNabavke = DateTime.Now.AddDays(-3),
                URestauraciji = false,
                KnjigaISBN = "0000000000"
            };

            var result = await _controller.PromeniPrimerak("1001", dto);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());

            var bad = result as BadRequestObjectResult;
            Assert.That(bad!.Value!.ToString(), Is.EqualTo("Knjiga sa datim ISBN-om ne postoji!"));
        }

        [Test(Description = "PromeniPrimerak vraća BadRequest kada fali obavezno polje DatumNabavke")]
        public async Task PromeniPrimerak_NedostajeDatumNabavke_ReturnsBadRequest()
        {

            var dto = new PrimerakDTO
            {
                DatumNabavke = null,   
                URestauraciji = false,
                KnjigaISBN = "9788617181035"
            };

            var result = await _controller.PromeniPrimerak("2000", dto);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());

            var bad = result as BadRequestObjectResult;
            Assert.That(bad!.Value!.ToString(), Is.EqualTo("Unesite datum nabavke!"));
        }

        // ------------------- IzbrisiPrimerak -------------------

        [Test(Description = "IzbrisiPrimerak uspešno briše primerak kada nema aktivnih iznajmljivanja")]
        public async Task IzbrisiPrimerak_UspesnoBrisanje_ReturnsOk()
        {
            var result = await _controller.IzbrisiPrimerak("1000");

            Assert.That(result, Is.TypeOf<OkObjectResult>());

            var ok = result as OkObjectResult;
            Assert.That(ok!.Value!.ToString(),
                Is.EqualTo("Primerak sa inventarskim brojem '1000' je uspešno obrisan."));

            var obrisan = _context.Primerci.FirstOrDefault(p => p.InventarskiBroj == "1000");
            Assert.That(obrisan, Is.Null);
        }

        [Test(Description = "IzbrisiPrimerak vraća BadRequest kada primerak ima aktivno (nevraćeno) iznajmljivanje")]
        public async Task IzbrisiPrimerak_ImaAktivnoIznajmljivanje_ReturnsBadRequest()
        {
            var result = await _controller.IzbrisiPrimerak("1003");

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());

            var bad = result as BadRequestObjectResult;
            Assert.That(bad!.Value!.ToString(),
                Is.EqualTo("Primerak ne može biti obrisan jer ima aktivna (nevraćena) iznajmljivanja!"));

            var postoji = _context.Primerci.Any(p => p.InventarskiBroj == "1003");
            Assert.That(postoji, Is.True);
        }

        [Test(Description = "IzbrisiPrimerak vraća NotFound kada primerak sa datim inventarskim brojem ne postoji")]
        public async Task IzbrisiPrimerak_NePostojiInventarskiBroj_ReturnsNotFound()
        {
            var result = await _controller.IzbrisiPrimerak("1111");

            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());

            var notFound = result as NotFoundObjectResult;
            Assert.That(notFound!.Value!.ToString(),
                Is.EqualTo("Primerak sa datim inventarskim brojem ne postoji!"));
        }



    }
    
}