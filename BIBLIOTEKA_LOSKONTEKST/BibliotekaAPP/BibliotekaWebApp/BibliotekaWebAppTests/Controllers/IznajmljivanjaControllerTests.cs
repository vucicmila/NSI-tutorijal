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
    public class IznajmljivanjeControllerTests
    {
        private BibliotekaContext _context = null!;
        private IznajmljivanjeController _controller = null!;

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

            
            var primerak3 = new Primerak
            {
                InventarskiBroj = "1003",
                DatumNabavke = DateTime.Now.AddMonths(-1),
                Status = (int)StatusPrimerka.Dostupno, 
                Knjiga = knjiga1,
                Iznajmljivanja = new List<Iznajmljivanje>()
            };

            var primerak4 = new Primerak
            {
                InventarskiBroj = "1004",
                DatumNabavke = DateTime.Now.AddMonths(-3),
                Status = (int)StatusPrimerka.Dostupno, 
                Knjiga = knjiga2,
                Iznajmljivanja = new List<Iznajmljivanje>()
            };

            knjiga1.PrimerciKnjige.Add(primerak1);
            knjiga2.PrimerciKnjige.Add(primerak2);
            knjiga1.PrimerciKnjige.Add(primerak3);
            knjiga2.PrimerciKnjige.Add(primerak4);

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

            var clan3 = new Clan
            {
                BrojClanskeKarte = 1003,
                ImePrezime = "Marko Markovic",
                Email = "marko@mail.com",
                Telefon = "0641234567",
                DatumUclanjenja = DateTime.Now.AddYears(-2),
                ClanarinaVaziDo = DateTime.Now.AddMonths(3),
                BesplatnaClanarina = "Ne",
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

            var iznajmljivanje3 = new Iznajmljivanje
            {
                DatumIznajmljivanja = DateTime.Now.AddDays(-2),
                RokZaVracanje = DateTime.Now.AddDays(8),
                DatumVracanja = null,  
                Primerak = primerak3,
                Clan = clan3
            };

            clan1.Iznajmljivanja.Add(iznajmljivanje1);
            clan2.Iznajmljivanja.Add(iznajmljivanje2);
            clan3.Iznajmljivanja.Add(iznajmljivanje3);

            primerak1.Iznajmljivanja.Add(iznajmljivanje1);
            primerak2.Iznajmljivanja.Add(iznajmljivanje2);
            primerak3.Iznajmljivanja.Add(iznajmljivanje3);

            _context.Zanrovi.AddRange(zanr1, zanr2);
            _context.Autori.AddRange(autor1, autor2);
            _context.Knjige.AddRange(knjiga1, knjiga2);
            _context.Primerci.AddRange(primerak1, primerak2, primerak3, primerak4);
            _context.Clanovi.AddRange(clan1, clan2, clan3);
            _context.Iznajmljivanja.AddRange(iznajmljivanje1, iznajmljivanje2, iznajmljivanje3);

            _context.SaveChanges();

            _controller = new IznajmljivanjeController(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        // ----------------- PreuzmiSvaIznajmljivanja -----------------

        [Test(Description = "PreuzmiSvaIznajmljivanja vraća sve iznajmljivanja sortirana po datumu i broju članske karte")]
        public async Task PreuzmiSvaIznajmljivanja_VracaSvaIznajmljivanja_ReturnsOk()
        {
            var result = await _controller.PreuzmiSvaIznajmljivanja();
            Assert.That(result, Is.TypeOf<OkObjectResult>());

            var ok = result as OkObjectResult;
            var lista = ok!.Value as System.Collections.IEnumerable;
            CollectionAssert.IsNotEmpty(lista);
            Assert.That(lista!.Cast<object>().Count(), Is.EqualTo(_context.Iznajmljivanja.Count()));
        }

        [Test(Description = "PreuzmiSvaIznajmljivanja vraća praznu listu kada nema nijednog iznajmljivanja")]
        public async Task PreuzmiSvaIznajmljivanja_NemaIznajmljivanja_VracaPraznuListu()
        {
            _context.Iznajmljivanja.RemoveRange(_context.Iznajmljivanja);
            _context.SaveChanges();

            var result = await _controller.PreuzmiSvaIznajmljivanja();
            Assert.That(result, Is.TypeOf<OkObjectResult>());

            var ok = result as OkObjectResult;
            var lista = ok!.Value as System.Collections.IEnumerable;
            CollectionAssert.IsEmpty(lista);
        }

        [Test(Description = "PreuzmiSvaIznajmljivanja uključuje ispravno podatke o primerku i članu")]
        public async Task PreuzmiSvaIznajmljivanja_PodaciOPrimerkuIClanu_Sadrzani()
        {
            var result = await _controller.PreuzmiSvaIznajmljivanja();
            var ok = result as OkObjectResult;

            var json = System.Text.Json.JsonSerializer.Serialize(ok!.Value);

            var doc = System.Text.Json.JsonDocument.Parse(json);
            var prvi = doc.RootElement[0];

            var primerak = prvi.GetProperty("Primerak");
            Assert.That(primerak.GetProperty("InventarskiBroj").GetString(), Is.Not.Null.And.Not.Empty);
            Assert.That(primerak.GetProperty("KnjigaNaziv").GetString(), Is.Not.Null.And.Not.Empty);

            var clan = prvi.GetProperty("Clan");
            Assert.That(clan.GetProperty("BrojClanskeKarte").GetInt32(), Is.GreaterThan(0));
            Assert.That(clan.GetProperty("ImePrezime").GetString(), Is.Not.Null.And.Not.Empty);
        }

        // ----------------- PreuzmiIznajmljivanjaClana -----------------

        [Test(Description = "PreuzmiIznajmljivanjaClana vraća sva iznajmljivanja za postojećeg člana")]
        public async Task PreuzmiIznajmljivanjaClana_PostojeIznajmljivanja_VracaListu()
        {
            int brojClanskeKarte = 1002;

            var result = await _controller.PreuzmiIznajmljivanjaClana(brojClanskeKarte);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var json = System.Text.Json.JsonSerializer.Serialize(ok!.Value);
            var doc = System.Text.Json.JsonDocument.Parse(json);
            var lista = doc.RootElement;

            Assert.That(lista.GetArrayLength(), Is.GreaterThan(0));

            var prvi = lista[0];
            var primerak = prvi.GetProperty("Primerak");
            Assert.That(primerak.GetProperty("InventarskiBroj").GetString(), Is.Not.Null.And.Not.Empty);
            Assert.That(primerak.GetProperty("KnjigaNaziv").GetString(), Is.Not.Null.And.Not.Empty);

            var clan = prvi.GetProperty("Clan");
            Assert.That(clan.GetProperty("BrojClanskeKarte").GetInt32(), Is.EqualTo(brojClanskeKarte));
            Assert.That(clan.GetProperty("ImePrezime").GetString(), Is.Not.Null.And.Not.Empty);
        }

        [Test(Description = "PreuzmiIznajmljivanjaClana vraća poruku kada član nema iznajmljivanja")]
        public async Task PreuzmiIznajmljivanjaClana_NemaIznajmljivanja_VracaPoruku()
        {
            var clan = new Clan
            {
                BrojClanskeKarte = 9999,
                ImePrezime = "Test Clan",
                Email = "test@mail.com",
                Telefon = "0620000000",
                DatumUclanjenja = DateTime.Now.AddMonths(-1),
                ClanarinaVaziDo = DateTime.Now.AddMonths(6),
                BesplatnaClanarina = "Ne"
            };
            _context.Clanovi.Add(clan);
            _context.SaveChanges();

            var result = await _controller.PreuzmiIznajmljivanjaClana(clan.BrojClanskeKarte);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo("Član trenutno nema iznajmljivanja."));
        }

        [Test(Description = "PreuzmiIznajmljivanjaClana vraća NotFound za nepostojećeg člana")]
        public async Task PreuzmiIznajmljivanjaClana_NepostojeciClan_VracaNotFound()
        {
            int brojClanskeKarte = 8888; 
            var result = await _controller.PreuzmiIznajmljivanjaClana(brojClanskeKarte);

            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
            var notFound = result as NotFoundObjectResult;
            Assert.That(notFound!.Value, Is.EqualTo($"Član sa brojem članske karte '{brojClanskeKarte}' ne postoji."));
        }

        // ----------------- PreuzmiIznajmljivanjaPrimerka -----------------

        [Test(Description = "PreuzmiIznajmljivanjaPrimerka vraća sva iznajmljivanja za postojeći primerak")]
        public async Task PreuzmiIznajmljivanjaPrimerka_PostojeIznajmljivanja_VracaListu()
        {
            string inventarskiBroj = "1002";

            var result = await _controller.PreuzmiIznajmljivanjaPrimerka(inventarskiBroj);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var json = System.Text.Json.JsonSerializer.Serialize(ok!.Value);
            var doc = System.Text.Json.JsonDocument.Parse(json);
            var lista = doc.RootElement;

            Assert.That(lista.GetArrayLength(), Is.GreaterThan(0));

            var prvi = lista[0];
            var primerak = prvi.GetProperty("Primerak");
            Assert.That(primerak.GetProperty("InventarskiBroj").GetString(), Is.EqualTo(inventarskiBroj));
            Assert.That(primerak.GetProperty("KnjigaNaziv").GetString(), Is.Not.Null.And.Not.Empty);

            var clan = prvi.GetProperty("Clan");
            Assert.That(clan.GetProperty("BrojClanskeKarte").GetInt32(), Is.GreaterThan(0));
            Assert.That(clan.GetProperty("ImePrezime").GetString(), Is.Not.Null.And.Not.Empty);
        }

        [Test(Description = "PreuzmiIznajmljivanjaPrimerka vraća poruku kada primerak nema iznajmljivanja")]
        public async Task PreuzmiIznajmljivanjaPrimerka_NemaIznajmljivanja_VracaPoruku()
        {
            var knjiga = _context.Knjige.First();
            var primerak = new Primerak
            {
                InventarskiBroj = "9999",
                DatumNabavke = DateTime.Now.AddMonths(-1),
                Status = (int)StatusPrimerka.Dostupno,
                Knjiga = knjiga
            };
            _context.Primerci.Add(primerak);
            _context.SaveChanges();

            var result = await _controller.PreuzmiIznajmljivanjaPrimerka(primerak.InventarskiBroj);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo("Za dati primerak trenutno nema iznajmljivanja."));
        }

        [Test(Description = "PreuzmiIznajmljivanjaPrimerka vraća NotFound za nepostojeći primerak")]
        public async Task PreuzmiIznajmljivanjaPrimerka_NepostojeciPrimerak_VracaNotFound()
        {
            string inventarskiBroj = "8888"; 
            var result = await _controller.PreuzmiIznajmljivanjaPrimerka(inventarskiBroj);

            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
            var notFound = result as NotFoundObjectResult;
            Assert.That(notFound!.Value, Is.EqualTo($"Primerak sa inventarskim brojem '{inventarskiBroj}' ne postoji."));
        }

        // ----------------- PreuzmiNevracenaIznajmljivanjaPrimerka -----------------

        [Test(Description = "PreuzmiNevracenaIznajmljivanjaPrimerka vraća nevraćeno iznajmljivanje za dati primerak")]
        public async Task PreuzmiNevracenaIznajmljivanjaPrimerka_NevracenaPostoje_VracaListu()
        {
            string inventarskiBroj = "1002"; 

            var result = await _controller.PreuzmiNevracenaIznajmljivanjaPrimerka(inventarskiBroj);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var json = System.Text.Json.JsonSerializer.Serialize(ok!.Value);
            var doc = System.Text.Json.JsonDocument.Parse(json);
            var lista = doc.RootElement;

            Assert.That(lista.GetArrayLength(), Is.GreaterThan(0));

            var prvi = lista[0];
            var primerak = prvi.GetProperty("Primerak");
            Assert.That(primerak.GetProperty("InventarskiBroj").GetString(), Is.EqualTo(inventarskiBroj));
            Assert.That(primerak.GetProperty("KnjigaNaziv").GetString(), Is.Not.Null.And.Not.Empty);

            var clan = prvi.GetProperty("Clan");
            Assert.That(clan.GetProperty("BrojClanskeKarte").GetInt32(), Is.GreaterThan(0));
            Assert.That(clan.GetProperty("ImePrezime").GetString(), Is.Not.Null.And.Not.Empty);
        }

        [Test(Description = "PreuzmiNevracenaIznajmljivanjaPrimerka vraća poruku kada primerak nema nevraćenih iznajmljivanja")]
        public async Task PreuzmiNevracenaIznajmljivanjaPrimerka_NemaNevracenih_VracaPoruku()
        {
            var knjiga = _context.Knjige.First();
            var primerak = new Primerak
            {
                InventarskiBroj = "9998",
                DatumNabavke = DateTime.Now.AddMonths(-1),
                Status = (int)StatusPrimerka.Dostupno,
                Knjiga = knjiga
            };
            _context.Primerci.Add(primerak);
            _context.SaveChanges();

            var result = await _controller.PreuzmiNevracenaIznajmljivanjaPrimerka(primerak.InventarskiBroj);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo("Za dati primerak trenutno nema nevraćenih iznajmljivanja."));
        }

        [Test(Description = "PreuzmiNevracenaIznajmljivanjaPrimerka vraća NotFound kada primerak ne postoji")]
        public async Task PreuzmiNevracenaIznajmljivanjaPrimerka_NepostojeciPrimerak_VracaNotFound()
        {
            string inventarskiBroj = "8888"; 
            var result = await _controller.PreuzmiNevracenaIznajmljivanjaPrimerka(inventarskiBroj);

            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
            var notFound = result as NotFoundObjectResult;
            Assert.That(notFound!.Value, Is.EqualTo($"Primerak sa inventarskim brojem '{inventarskiBroj}' ne postoji."));
        }

        // ----------------- PreuzmiPrekoracenaIznajmljivanjaPrimerka -----------------

        [Test(Description = "PreuzmiPrekoracenaIznajmljivanjaPrimerka vraća sva prekoračena iznajmljivanja za dati primerak")]
        public async Task PreuzmiPrekoracenaIznajmljivanjaPrimerka_PrekoracenaPostoje_VracaListu()
        {
            string inventarskiBroj = "1002"; 

            var iznajmljivanje = _context.Iznajmljivanja.First(i => i.Primerak!.InventarskiBroj == inventarskiBroj);
            iznajmljivanje.RokZaVracanje = DateTime.Now.AddDays(-1);
            _context.SaveChanges();

            var result = await _controller.PreuzmiPrekoracenaIznajmljivanjaPrimerka(inventarskiBroj);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var json = System.Text.Json.JsonSerializer.Serialize(ok!.Value);
            var doc = System.Text.Json.JsonDocument.Parse(json);
            var lista = doc.RootElement;

            Assert.That(lista.GetArrayLength(), Is.GreaterThan(0));

            var prvi = lista[0];
            var primerak = prvi.GetProperty("Primerak");
            Assert.That(primerak.GetProperty("InventarskiBroj").GetString(), Is.EqualTo(inventarskiBroj));
            Assert.That(primerak.GetProperty("KnjigaNaziv").GetString(), Is.Not.Null.And.Not.Empty);

            var clan = prvi.GetProperty("Clan");
            Assert.That(clan.GetProperty("BrojClanskeKarte").GetInt32(), Is.GreaterThan(0));
            Assert.That(clan.GetProperty("ImePrezime").GetString(), Is.Not.Null.And.Not.Empty);
        }

        [Test(Description = "PreuzmiPrekoracenaIznajmljivanjaPrimerka vraća poruku kada primerak nema prekoračenih iznajmljivanja")]
        public async Task PreuzmiPrekoracenaIznajmljivanjaPrimerka_NemaPrekoracenih_VracaPoruku()
        {
            string inventarskiBroj = "1001"; 

            var result = await _controller.PreuzmiPrekoracenaIznajmljivanjaPrimerka(inventarskiBroj);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo("Za dati primerak trenutno nema prekoračenih iznajmljivanja."));
        }

        [Test(Description = "PreuzmiPrekoracenaIznajmljivanjaPrimerka vraća NotFound kada primerak ne postoji")]
        public async Task PreuzmiPrekoracenaIznajmljivanjaPrimerka_NepostojeciPrimerak_VracaNotFound()
        {
            string inventarskiBroj = "9999"; 
            var result = await _controller.PreuzmiPrekoracenaIznajmljivanjaPrimerka(inventarskiBroj);

            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
            var notFound = result as NotFoundObjectResult;
            Assert.That(notFound!.Value, Is.EqualTo($"Primerak sa inventarskim brojem '{inventarskiBroj}' ne postoji."));
        }

        // ----------------- PreuzmiNevracenaIznajmljivanjaClana -----------------

        [Test(Description = "PreuzmiNevracenaIznajmljivanjaClana vraća sva nevraćena iznajmljivanja za datog člana")]
        public async Task PreuzmiNevracenaIznajmljivanjaClana_NevracenaPostoje_VracaListu()
        {
            int brojClanskeKarte = 1002; 

            var result = await _controller.PreuzmiNevracenaIznajmljivanjaClana(brojClanskeKarte);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var json = System.Text.Json.JsonSerializer.Serialize(ok!.Value);
            var doc = System.Text.Json.JsonDocument.Parse(json);
            var lista = doc.RootElement;

            Assert.That(lista.GetArrayLength(), Is.GreaterThan(0));

            var prvi = lista[0];
            var primerak = prvi.GetProperty("Primerak");
            Assert.That(primerak.GetProperty("InventarskiBroj").GetString(), Is.Not.Null.And.Not.Empty);
            Assert.That(primerak.GetProperty("KnjigaNaziv").GetString(), Is.Not.Null.And.Not.Empty);

            var clan = prvi.GetProperty("Clan");
            Assert.That(clan.GetProperty("BrojClanskeKarte").GetInt32(), Is.EqualTo(brojClanskeKarte));
            Assert.That(clan.GetProperty("ImePrezime").GetString(), Is.Not.Null.And.Not.Empty);
        }

        [Test(Description = "PreuzmiNevracenaIznajmljivanjaClana vraća poruku kada član nema nevraćena iznajmljivanja")]
        public async Task PreuzmiNevracenaIznajmljivanjaClana_NemaNevracenih_VracaPoruku()
        {
            int brojClanskeKarte = 1001; 

            var result = await _controller.PreuzmiNevracenaIznajmljivanjaClana(brojClanskeKarte);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo("Član trenutno nema nevraćena iznajmljivanja."));
        }

        [Test(Description = "PreuzmiNevracenaIznajmljivanjaClana vraća NotFound kada član ne postoji")]
        public async Task PreuzmiNevracenaIznajmljivanjaClana_NepostojeciClan_VracaNotFound()
        {
            int brojClanskeKarte = 9999; 
            var result = await _controller.PreuzmiNevracenaIznajmljivanjaClana(brojClanskeKarte);

            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
            var notFound = result as NotFoundObjectResult;
            Assert.That(notFound!.Value, Is.EqualTo($"Član sa brojem članske karte '{brojClanskeKarte}' ne postoji."));
        }

        // ----------------- PreuzmiPrekoracenaIznajmljivanjaClana -----------------

        [Test(Description = "PreuzmiPrekoracenaIznajmljivanjaClana vraća listu svih prekoračenih iznajmljivanja za datog člana")]
        public async Task PreuzmiPrekoracenaIznajmljivanjaClana_PrekoracenaPostoje_VracaListu()
        {
            string inventarskiBroj = "1002"; 

            var iznajmljivanje = _context.Iznajmljivanja.First(i => i.Primerak!.InventarskiBroj == inventarskiBroj);
            iznajmljivanje.RokZaVracanje = DateTime.Now.AddDays(-1);
            _context.SaveChanges();

            int brojClanskeKarte = 1002; 
            var result = await _controller.PreuzmiPrekoracenaIznajmljivanjaClana(brojClanskeKarte);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var json = System.Text.Json.JsonSerializer.Serialize(ok!.Value);
            var doc = System.Text.Json.JsonDocument.Parse(json);
            var lista = doc.RootElement;

            Assert.That(lista.GetArrayLength(), Is.GreaterThan(0));

            var prvi = lista[0];
            var primerak = prvi.GetProperty("Primerak");
            Assert.That(primerak.GetProperty("InventarskiBroj").GetString(), Is.Not.Null.And.Not.Empty);
            Assert.That(primerak.GetProperty("KnjigaNaziv").GetString(), Is.Not.Null.And.Not.Empty);

            var clan = prvi.GetProperty("Clan");
            Assert.That(clan.GetProperty("BrojClanskeKarte").GetInt32(), Is.EqualTo(brojClanskeKarte));
            Assert.That(clan.GetProperty("ImePrezime").GetString(), Is.Not.Null.And.Not.Empty);
        }

        [Test(Description = "PreuzmiPrekoracenaIznajmljivanjaClana vraća praznu listu kada nema prekoračenih iznajmljivanja")]
        public async Task PreuzmiPrekoracenaIznajmljivanjaClana_NemaPrekoracenih_VracaPraznuListu()
        {
            int brojClanskeKarte = 1001; 
            var result = await _controller.PreuzmiPrekoracenaIznajmljivanjaClana(brojClanskeKarte);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var lista = ok!.Value as System.Collections.IEnumerable;
            Assert.That(lista, Is.Not.Null);
            Assert.That(lista!.Cast<object>().Count(), Is.EqualTo(0));
        }

        [Test(Description = "PreuzmiPrekoracenaIznajmljivanjaClana vraća NotFound kada član ne postoji")]
        public async Task PreuzmiPrekoracenaIznajmljivanjaClana_NepostojeciClan_VracaNotFound()
        {
            int brojClanskeKarte = 9999; 
            var result = await _controller.PreuzmiPrekoracenaIznajmljivanjaClana(brojClanskeKarte);

            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
            var notFound = result as NotFoundObjectResult;
            Assert.That(notFound!.Value, Is.EqualTo($"Član sa brojem članske karte '{brojClanskeKarte}' ne postoji."));
        }
        
        // ----------------- PreuzmiSvaNevracenaIznajmljivanja -----------------

        [Test(Description = "PreuzmiSvaNevracenaIznajmljivanja vraća listu svih trenutno nevraćenih iznajmljivanja")]
        public async Task PreuzmiSvaNevracenaIznajmljivanja_PostojeNevracena_VracaListu()
        {
            var result = await _controller.PreuzmiSvaNevracenaIznajmljivanja();
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var json = System.Text.Json.JsonSerializer.Serialize(ok!.Value);
            var doc = System.Text.Json.JsonDocument.Parse(json);
            var lista = doc.RootElement;

            Assert.That(lista.GetArrayLength(), Is.GreaterThan(0));

            var prvi = lista[0];
            var primerak = prvi.GetProperty("Primerak");
            Assert.That(primerak.GetProperty("InventarskiBroj").GetString(), Is.Not.Null.And.Not.Empty);
            Assert.That(primerak.GetProperty("KnjigaNaziv").GetString(), Is.Not.Null.And.Not.Empty);

            var clan = prvi.GetProperty("Clan");
            Assert.That(clan.GetProperty("BrojClanskeKarte").GetInt32(), Is.GreaterThan(0));
            Assert.That(clan.GetProperty("ImePrezime").GetString(), Is.Not.Null.And.Not.Empty);
        }

        [Test(Description = "PreuzmiSvaNevracenaIznajmljivanja vraća poruku kada nema nevraćenih iznajmljivanja")]
        public async Task PreuzmiSvaNevracenaIznajmljivanja_NemaNevracenih_VracaPoruku()
        {
            foreach (var i in _context.Iznajmljivanja)
                i.DatumVracanja = DateTime.Now;

            await _context.SaveChangesAsync();

            var result = await _controller.PreuzmiSvaNevracenaIznajmljivanja();
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo("Trenutno nema nevraćenih iznajmljivanja."));
        }

        [Test(Description = "PreuzmiSvaNevracenaIznajmljivanja vraća BadRequest u slučaju greške")]
        public async Task PreuzmiSvaNevracenaIznajmljivanja_Greska_ReturnsBadRequest()
        {
            var stariContext = _controller.Context;
            _controller.Context = null!; 

            var result = await _controller.PreuzmiSvaNevracenaIznajmljivanja();
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());

            _controller.Context = stariContext; 
        }

        // ----------------- PreuzmiSvaPrekoracenaIznajmljivanja -----------------

        [Test(Description = "PreuzmiSvaPrekoracenaIznajmljivanja vraća listu svih trenutno prekoračenih iznajmljivanja")]
        public async Task PreuzmiSvaPrekoracenaIznajmljivanja_PostojePrekoracena_VracaListu()
        {
            string inventarskiBroj = "1002"; 

            var iznajmljivanje = _context.Iznajmljivanja.First(i => i.Primerak!.InventarskiBroj == inventarskiBroj);
            iznajmljivanje.RokZaVracanje = DateTime.Now.AddDays(-1);
            _context.SaveChanges();

            var result = await _controller.PreuzmiSvaPrekoracenaIznajmljivanja();
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var json = System.Text.Json.JsonSerializer.Serialize(ok!.Value);
            var doc = System.Text.Json.JsonDocument.Parse(json);
            var lista = doc.RootElement;

            Assert.That(lista.GetArrayLength(), Is.GreaterThan(0));

            var prvi = lista[0];
            var primerak = prvi.GetProperty("Primerak");
            Assert.That(primerak.GetProperty("InventarskiBroj").GetString(), Is.Not.Null.And.Not.Empty);
            Assert.That(primerak.GetProperty("KnjigaNaziv").GetString(), Is.Not.Null.And.Not.Empty);

            var clan = prvi.GetProperty("Clan");
            Assert.That(clan.GetProperty("BrojClanskeKarte").GetInt32(), Is.GreaterThan(0));
            Assert.That(clan.GetProperty("ImePrezime").GetString(), Is.Not.Null.And.Not.Empty);
        }

        [Test(Description = "PreuzmiSvaPrekoracenaIznajmljivanja vraća poruku kada nema prekoračenih iznajmljivanja")]
        public async Task PreuzmiSvaPrekoracenaIznajmljivanja_NemaPrekoracenih_VracaPoruku()
        {
            foreach (var i in _context.Iznajmljivanja)
            {
                i.RokZaVracanje = DateTime.Now.AddDays(5);
                i.DatumVracanja = DateTime.Now;
            }
            await _context.SaveChangesAsync();

            var result = await _controller.PreuzmiSvaPrekoracenaIznajmljivanja();
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo("Trenutno nema prekoračenih iznajmljivanja."));
        }

        [Test(Description = "PreuzmiSvaPrekoracenaIznajmljivanja vraća BadRequest u slučaju greške")]
        public async Task PreuzmiSvaPrekoracenaIznajmljivanja_Greska_ReturnsBadRequest()
        {
            var stariContext = _controller.Context;
            _controller.Context = null!; 

            var result = await _controller.PreuzmiSvaPrekoracenaIznajmljivanja();
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());

            _controller.Context = stariContext; 
        }

        // ----------------- DodajIznajmljivanje -----------------

        [Test(Description = "DodajIznajmljivanje uspešno dodaje iznajmljivanje za dostupni primerak i člana")]
        public async Task DodajIznajmljivanje_ValidniPodaci_Uspesno()
        {
            var dto = new DodavanjeIznajmljivanjaDTO
            {
                PrimerakInventarskiBroj = "1004",
                ClanBrojClanskeKarte = 1003
            };

            var result = await _controller.DodajIznajmljivanje(dto);
            var ok = result as OkObjectResult;

            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo("Iznajmljivanje je uspešno dodato!"));

            var primerak = await _context.Primerci.FirstAsync(p => p.InventarskiBroj == "1004");
            Assert.That(primerak.Status, Is.EqualTo((int)StatusPrimerka.Iznajmljeno));

            var iznajmljivanje = await _context.Iznajmljivanja
                .FirstOrDefaultAsync(i => i.Primerak!.ID == primerak.ID && i.Clan!.BrojClanskeKarte == 1003 && i.DatumVracanja == null);
            Assert.That(iznajmljivanje, Is.Not.Null);
        }

        [Test(Description = "DodajIznajmljivanje vraća NotFound kada primerak ne postoji")]
        public async Task DodajIznajmljivanje_NepostojeciPrimerak_NotFound()
        {
            var dto = new DodavanjeIznajmljivanjaDTO
            {
                PrimerakInventarskiBroj = "9999", 
                ClanBrojClanskeKarte = 1003
            };

            var result = await _controller.DodajIznajmljivanje(dto);
            var notFound = result as NotFoundObjectResult;

            Assert.That(notFound, Is.Not.Null);
            Assert.That(notFound!.Value, Is.EqualTo("Primerak sa inventarskim brojem '9999' ne postoji!"));
        }

        [Test(Description = "DodajIznajmljivanje vraća BadRequest kada član ima prekoračena iznajmljivanja")]
        public async Task DodajIznajmljivanje_ClanSaPrekoracenim_BadRequest()
        {
            var prekoraceno = _context.Iznajmljivanja.First(i => i.Clan!.BrojClanskeKarte == 1002);
            prekoraceno.RokZaVracanje = DateTime.Now.AddDays(-1);
            prekoraceno.DatumVracanja = null;
            await _context.SaveChangesAsync();

            var dto = new DodavanjeIznajmljivanjaDTO
            {
                PrimerakInventarskiBroj = "1003", 
                ClanBrojClanskeKarte = 1002
            };

            var result = await _controller.DodajIznajmljivanje(dto);
            var badRequest = result as BadRequestObjectResult;

            Assert.That(badRequest, Is.Not.Null);
            Assert.That(badRequest!.Value, Is.EqualTo("Član ima nevraćena iznajmljivanja sa prekoračenim rokom. Nije moguće iznajmiti novu knjigu."));
        }

        // ----------------- ProduziRokZaVracanje -----------------

       [Test(Description = "ProduziRokZaVracanje uspešno produžava rok za vraćanje iznajmljivanja")]
        public async Task ProduziRokZaVracanje_ValidniPodaci_Uspesno()
        {
            var iznajmljivanje = await _context.Iznajmljivanja
                .FirstAsync(i => i.Primerak!.InventarskiBroj == "1003" && i.Clan!.BrojClanskeKarte == 1003);

            string datum = iznajmljivanje.DatumIznajmljivanja.ToString("dd.MM.yyyy. HH:mm");

            var result = await _controller.ProduziRokZaVracanje(
                primerakInventarskiBroj: "1003",
                clanBrojClanskeKarte: 1003,
                datumIznajmljivanja: datum
            );

            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var data = Newtonsoft.Json.Linq.JObject.FromObject(ok!.Value!);

            Assert.That((DateTime)data["rokZaVracanje"]!, Is.EqualTo(iznajmljivanje.RokZaVracanje));
            Assert.That(data["datumVracanja"]!.Type, Is.EqualTo(Newtonsoft.Json.Linq.JTokenType.Null));

        }

        [Test(Description = "ProduziRokZaVracanje vraća BadRequest kada se prosledi null ili prazan inventarski broj")]
        public async Task ProduziRokZaVracanje_NullInventarskiBroj_BadRequest()
        {
            var result = await _controller.ProduziRokZaVracanje(
                primerakInventarskiBroj: null!,
                clanBrojClanskeKarte: 1003,
                datumIznajmljivanja: "01.01.2024. 12:00"
            );

            var badRequest = result as BadRequestObjectResult;
            Assert.That(badRequest, Is.Not.Null);
            Assert.That(badRequest!.Value, Is.EqualTo("Inventarski broj primerka nije validan."));
        }

        [Test(Description = "ProduziRokZaVracanje vraća NotFound kada iznajmljivanje ne postoji")]
        public async Task ProduziRokZaVracanje_NevalidnoIznajmljivanje_NotFound()
        {
            var result = await _controller.ProduziRokZaVracanje(
                primerakInventarskiBroj: "9999", 
                clanBrojClanskeKarte: 1003,
                datumIznajmljivanja: "01.01.2024. 12:00"
            );

            var notFound = result as NotFoundObjectResult;
            Assert.That(notFound, Is.Not.Null);
            Assert.That(notFound!.Value, Is.EqualTo("Iznajmljivanje nije pronađeno."));
        }

        // ----------------- VratiIznajmljivanje -----------------

        [Test(Description = "VratiIznajmljivanje uspešno vraća iznajmljivanje i menja status primerka")]
        public async Task VratiIznajmljivanje_ValidniPodaci_Uspesno()
        {
            var iznajmljivanje = await _context.Iznajmljivanja
                .FirstAsync(i => i.Primerak!.InventarskiBroj == "1003" && i.Clan!.BrojClanskeKarte == 1003);

            string datum = iznajmljivanje.DatumIznajmljivanja.ToString("dd.MM.yyyy. HH:mm");

            var result = await _controller.VratiIznajmljivanje(
                primerakInventarskiBroj: "1003",
                clanBrojClanskeKarte: 1003,
                datumIznajmljivanja: datum
            );

            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var data = Newtonsoft.Json.Linq.JObject.FromObject(ok!.Value!);

            Assert.That((DateTime)data["rokZaVracanje"]!, Is.EqualTo(iznajmljivanje.RokZaVracanje));

            Assert.That(data["datumVracanja"]!.Type, Is.EqualTo(Newtonsoft.Json.Linq.JTokenType.Date));

            var primerak = await _context.Primerci.FirstAsync(p => p.InventarskiBroj == "1003");
            Assert.That(primerak.Status, Is.EqualTo((int)StatusPrimerka.Dostupno));
        }

        [Test(Description = "VratiIznajmljivanje vraća BadRequest kada su prosleđeni null/nevalidni podaci")]
        public async Task VratiIznajmljivanje_NullPodaci_BadRequest()
        {
            var result = await _controller.VratiIznajmljivanje(
                primerakInventarskiBroj: null!,
                clanBrojClanskeKarte: 0,
                datumIznajmljivanja: ""
            );

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
            var badRequest = result as BadRequestObjectResult;
            Assert.That(badRequest!.Value, Is.Not.Null);
        }

        [Test(Description = "VratiIznajmljivanje vraća NotFound kada iznajmljivanje ne postoji")]
        public async Task VratiIznajmljivanje_NevalidnoIznajmljivanje_NotFound()
        {
            var result = await _controller.VratiIznajmljivanje(
                primerakInventarskiBroj: "9999",
                clanBrojClanskeKarte: 9999,
                datumIznajmljivanja: DateTime.Now.ToString("dd.MM.yyyy. HH:mm")
            );

            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
            var notFound = result as NotFoundObjectResult;
            Assert.That(notFound!.Value, Is.EqualTo("Iznajmljivanje nije pronađeno."));
        }

        // ----------------- PromeniIznajmljivanje -----------------

        [Test(Description = "PromeniIznajmljivanje uspešno menja iznajmljivanje")]
        public async Task PromeniIznajmljivanje_ValidniPodaci_Uspesno()
        {
            var iznajmljivanje = await _context.Iznajmljivanja
                .FirstAsync(i => i.Primerak!.InventarskiBroj == "1003" && i.Clan!.BrojClanskeKarte == 1003);

            string datum = iznajmljivanje.DatumIznajmljivanja.ToString("dd.MM.yyyy. HH:mm");

            var dto = new IznajmljivanjeDTO
            {
                DatumVracanja = DateTime.Today, 
                DatumIznajmljivanja = iznajmljivanje.DatumIznajmljivanja,
                ProduziRok = true,
                ClanBrojClanskeKarte = 1003,
                PrimerakInventarskiBroj = "1003"
            };

            var result = await _controller.PromeniIznajmljivanje(dto, "1003", 1003, datum);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var ok = (OkObjectResult)result;
            Assert.That(ok.Value as string, Is.EqualTo("Iznajmljivanje uspešno ažurirano!"));

            var primerak = await _context.Primerci.FirstAsync(p => p.InventarskiBroj == "1003");
            Assert.That(primerak.Status, Is.EqualTo((int)StatusPrimerka.Dostupno));
        }

        [Test(Description = "PromeniIznajmljivanje vraća BadRequest kada DTO sadrži nevalidan podatak")]
        public async Task PromeniIznajmljivanje_InvalidDTO_BadRequest()
        {
            var iznajmljivanje = await _context.Iznajmljivanja
                .FirstAsync(i => i.Primerak!.InventarskiBroj == "1003" && i.Clan!.BrojClanskeKarte == 1003);

            string datum = iznajmljivanje.DatumIznajmljivanja.ToString("dd.MM.yyyy. HH:mm");

            var dto = new IznajmljivanjeDTO
            {
                DatumIznajmljivanja = iznajmljivanje.DatumIznajmljivanja,
                ClanBrojClanskeKarte = 999999, 
                PrimerakInventarskiBroj = "1003",
                ProduziRok = false
            };

            var result = await _controller.PromeniIznajmljivanje(dto, "1003", 1003, datum);

            var bad = result as BadRequestObjectResult;
            Assert.That(bad, Is.Not.Null);
            Assert.That(bad!.Value, Is.EqualTo("Novi broj članske karte nije u validnom opsegu!"));
        }

        [Test(Description = "PromeniIznajmljivanje vraća BadRequest kada podaci za pronalaženje iznajmljivanja nisu prosleđeni")]
        public async Task PromeniIznajmljivanje_NullPodaci_NotFound()
        {
            var dto = new IznajmljivanjeDTO
            {
                DatumIznajmljivanja = DateTime.Now,
                ClanBrojClanskeKarte = 1003,
                PrimerakInventarskiBroj = "1003",
                ProduziRok = false
            };

            var result = await _controller.PromeniIznajmljivanje(dto, "1003", 1003, null!);

            var bad = result as BadRequestObjectResult;
            Assert.That(bad, Is.Not.Null);
            Assert.That(bad!.Value, Is.EqualTo("Datum iznajmljivanja nije prosleđen."));
        }

        // ----------------- IzbrisiIznajmljivanje -----------------

        [Test(Description = "IzbrisiIznajmljivanje uspešno briše iznajmljivanje koje je vraćeno")]
        public async Task IzbrisiIznajmljivanje_Validno_Uspesno()
        {
            var iznajmljivanje = await _context.Iznajmljivanja
                .FirstAsync(i => i.Primerak!.InventarskiBroj == "1001" && i.Clan!.BrojClanskeKarte == 1001 && i.DatumVracanja != null);

            string datum = iznajmljivanje.DatumIznajmljivanja.ToString("dd.MM.yyyy. HH:mm");

            var result = await _controller.IzbrisiIznajmljivanje("1001", 1001, datum);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var ok = (OkObjectResult)result;
            Assert.That(ok.Value as string, Is.EqualTo("Iznajmljivanje je uspešno izbrisano."));

            var postoji = await _context.Iznajmljivanja
                .AnyAsync(i => i.Primerak!.InventarskiBroj == "1001" && i.Clan!.BrojClanskeKarte == 1001 && i.DatumIznajmljivanja == iznajmljivanje.DatumIznajmljivanja);
            Assert.That(postoji, Is.False);
        }

        [Test(Description = "IzbrisiIznajmljivanje ne može da obriše iznajmljivanje koje nije vraćeno")]
        public async Task IzbrisiIznajmljivanje_NijeVraceno_BadRequest()
        {
            var iznajmljivanje = await _context.Iznajmljivanja
                .FirstAsync(i => i.Primerak!.InventarskiBroj == "1002" && i.Clan!.BrojClanskeKarte == 1002 && i.DatumVracanja == null);

            string datum = iznajmljivanje.DatumIznajmljivanja.ToString("dd.MM.yyyy. HH:mm");

            var result = await _controller.IzbrisiIznajmljivanje("1002", 1002, datum);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var bad = (BadRequestObjectResult)result;
            Assert.That(bad.Value as string, Is.EqualTo("Iznajmljivanje ne može biti obrisano jer knjiga još uvek nije vraćena."));
        }

        [Test(Description = "IzbrisiIznajmljivanje sa nevalidnim podacima vraća BadRequest")]
        public async Task IzbrisiIznajmljivanje_NevalidniPodaci_BadRequest()
        {
            var result = await _controller.IzbrisiIznajmljivanje("", 50, "invalid-datum");

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var bad = (BadRequestObjectResult)result;
            Assert.That(bad.Value as string, Is.Not.Null.And.Not.Empty);
        }


    }
    
}