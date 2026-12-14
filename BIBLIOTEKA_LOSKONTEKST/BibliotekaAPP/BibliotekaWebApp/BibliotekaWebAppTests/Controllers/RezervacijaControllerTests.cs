using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using BibliotekaWebApp.Controllers;
using Models;
using DTO;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace BibliotekaWebAppTests.Controllers
{
    [TestFixture]
    public class RezervacijaControllerTests
    {
        private BibliotekaContext _context = null!;
        private RezervacijaController _controller = null!;

        private Knjiga _knjiga1 = null!;
        private Knjiga _knjiga2 = null!;
        private Knjiga _knjiga3 = null!;
        private Knjiga _knjiga4 = null!;
        private Knjiga _knjiga5 = null!;

        private Primerak _primerak2 = null!;
        private Primerak _primerak3 = null!;
        private Primerak _primerak5 = null!;
        private Primerak _primerak6 = null!;

        private Rezervacija _reza1 = null!;
        private Rezervacija _reza2 = null!;
        private Rezervacija _reza3 = null!;
        private Rezervacija _reza4 = null!;
        private Rezervacija _reza5 = null!;
        private Rezervacija _reza7 = null!;
        private Rezervacija _reza8 = null!;
        private Rezervacija _reza9 = null!;
        private Rezervacija _reza10 = null!;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<BibliotekaContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new BibliotekaContext(options);

            var zanr = new Zanr { Naziv = "Roman" };
            var autor = new Autor
            {
                ImePrezime = "Autor Test",
                DatumRodjenja = new DateTime(1970, 1, 1),
                DrzavaRodjenja = "Srbija"
            };

            _knjiga1 = new Knjiga
            {
                Naziv = "Knjiga 1",
                ISBN = "1234567890",
                GodinaIzdavanja = 2020,
                Jezik = "Srpski",
                Zanr = zanr,
                Autor = autor,
                PrimerciKnjige = new List<Primerak>()
            };

            _knjiga2 = new Knjiga
            {
                Naziv = "Knjiga 2",
                ISBN = "0987654321",
                GodinaIzdavanja = 2021,
                Jezik = "Srpski",
                Zanr = zanr,
                Autor = autor,
                PrimerciKnjige = new List<Primerak>()
            };

            _knjiga3 = new Knjiga
            {
                Naziv = "Knjiga 3",
                ISBN = "1112223334",
                GodinaIzdavanja = 2022,
                Jezik = "Srpski",
                Zanr = zanr,
                Autor = autor,
                PrimerciKnjige = new List<Primerak>()
            };

            _knjiga4 = new Knjiga
            {
                Naziv = "Knjiga 4",
                ISBN = "4445556667",
                GodinaIzdavanja = 2023,
                Jezik = "Srpski",
                Zanr = zanr,
                Autor = autor,
                PrimerciKnjige = new List<Primerak>()
            };

            _knjiga5 = new Knjiga
            {
                Naziv = "Knjiga 5",
                ISBN = "7778889990",
                GodinaIzdavanja = 2024,
                Jezik = "Srpski",
                Zanr = zanr,
                Autor = autor,
                PrimerciKnjige = new List<Primerak>()
            };

            var primerak1 = new Primerak
            {
                InventarskiBroj = "1001",
                DatumNabavke = DateTime.Now.AddMonths(-6),
                Status = (int)StatusPrimerka.Iznajmljeno,
                Knjiga = _knjiga1,
                Iznajmljivanja = new List<Iznajmljivanje>()
            };

            _primerak2 = new Primerak
            {
                InventarskiBroj = "1002",
                DatumNabavke = DateTime.Now.AddMonths(-5),
                Status = (int)StatusPrimerka.Rezervisano,
                Knjiga = _knjiga2,
                Iznajmljivanja = new List<Iznajmljivanje>()
            };

            _primerak3 = new Primerak
            {
                InventarskiBroj = "1003",
                DatumNabavke = DateTime.Now.AddMonths(-4),
                Status = (int)StatusPrimerka.Dostupno,
                Knjiga = _knjiga2,
                Iznajmljivanja = new List<Iznajmljivanje>()
            };

            var primerak4 = new Primerak
            {
                InventarskiBroj = "1004",
                DatumNabavke = DateTime.Now.AddMonths(-3),
                Status = (int)StatusPrimerka.Iznajmljeno,
                Knjiga = _knjiga3,
                Iznajmljivanja = new List<Iznajmljivanje>()
            };

            _primerak5 = new Primerak
            {
                InventarskiBroj = "1005",
                DatumNabavke = DateTime.Now.AddMonths(-2),
                Status = (int)StatusPrimerka.Rezervisano,
                Knjiga = _knjiga4,
                Iznajmljivanja = new List<Iznajmljivanje>()
            };

            _primerak6 = new Primerak
            {
                InventarskiBroj = "1006",
                DatumNabavke = DateTime.Now.AddMonths(-1),
                Status = (int)StatusPrimerka.Rezervisano,
                Knjiga = _knjiga5,
                Iznajmljivanja = new List<Iznajmljivanje>()
            };

            _knjiga1.PrimerciKnjige.Add(primerak1);
            _knjiga2.PrimerciKnjige.Add(_primerak2);
            _knjiga2.PrimerciKnjige.Add(_primerak3);
            _knjiga3.PrimerciKnjige.Add(primerak4);
            _knjiga4.PrimerciKnjige.Add(_primerak5);
            _knjiga5.PrimerciKnjige.Add(_primerak6);

            var clan1 = new Clan
            {
                BrojClanskeKarte = 1001,
                ImePrezime = "Petar Petrovic",
                Email = "petar@mail.com",
                Telefon = "0623456789",
                DatumUclanjenja = DateTime.Now.AddYears(-1),
                ClanarinaVaziDo = DateTime.Now.AddMonths(1),
                BesplatnaClanarina = "Ne",
                Iznajmljivanja = new List<Iznajmljivanje>(),
                Rezervacije = new List<Rezervacija>()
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
                Iznajmljivanja = new List<Iznajmljivanje>(),
                Rezervacije = new List<Rezervacija>()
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
                Iznajmljivanja = new List<Iznajmljivanje>(),
                Rezervacije = new List<Rezervacija>()
            };

            var clan4 = new Clan
            {
                BrojClanskeKarte = 1004,
                ImePrezime = "Istekla Clanarina",
                Email = "istekla@mail.com",
                Telefon = "0611111111",
                DatumUclanjenja = DateTime.Now.AddYears(-3),
                ClanarinaVaziDo = DateTime.Now.AddDays(-1),
                BesplatnaClanarina = "Ne",
                Iznajmljivanja = new List<Iznajmljivanje>(),
                Rezervacije = new List<Rezervacija>()
            };

            var iznajmljivanje1 = new Iznajmljivanje
            {
                DatumIznajmljivanja = DateTime.Now.AddDays(-5),
                RokZaVracanje = DateTime.Now.AddDays(5),
                DatumVracanja = null,
                Primerak = primerak1,
                Clan = clan3
            };

            var iznajmljivanje2 = new Iznajmljivanje
            {
                DatumIznajmljivanja = DateTime.Now.AddDays(-6),
                RokZaVracanje = DateTime.Now.AddDays(4),
                DatumVracanja = null,
                Primerak = primerak4,
                Clan = clan1
            };

            clan3.Iznajmljivanja.Add(iznajmljivanje1);
            clan1.Iznajmljivanja.Add(iznajmljivanje2);
            primerak1.Iznajmljivanja.Add(iznajmljivanje1);
            primerak4.Iznajmljivanja.Add(iznajmljivanje2);

            _reza1 = new Rezervacija
            {
                DatumRezervacije = DateTime.Now.AddDays(-2),
                Status = (int)RezervacijaStatus.Aktivna,
                Knjiga = _knjiga1,
                Clan = clan1
            };

            _reza2 = new Rezervacija
            {
                DatumRezervacije = DateTime.Now.AddDays(-1),
                Status = (int)RezervacijaStatus.Aktivna,
                Knjiga = _knjiga1,
                Clan = clan2
            };

            _reza3 = new Rezervacija
            {
                DatumRezervacije = DateTime.Now.AddDays(-4),
                Status = (int)RezervacijaStatus.Spremna,
                RokZaPreuzimanje = DateTime.Now.AddDays(2),
                Knjiga = _knjiga2,
                Clan = clan1,
                Primerak = _primerak2
            };

            _reza4 = new Rezervacija
            {
                DatumRezervacije = DateTime.Now.AddDays(-6),
                Status = (int)RezervacijaStatus.Spremna,
                RokZaPreuzimanje = DateTime.Now.AddHours(-1),
                Knjiga = _knjiga4,
                Clan = clan2,
                Primerak = _primerak5
            };

            _reza5 = new Rezervacija
            {
                DatumRezervacije = DateTime.Now.AddDays(-5),
                Status = (int)RezervacijaStatus.Aktivna,
                Knjiga = _knjiga4,
                Clan = clan3
            };

            _reza7 = new Rezervacija
            {
                DatumRezervacije = DateTime.Now.AddDays(-3),
                Status = (int)RezervacijaStatus.Spremna,
                RokZaPreuzimanje = DateTime.Now.AddDays(2),
                Knjiga = _knjiga5,
                Clan = clan1,
                Primerak = _primerak6
            };

            _reza8 = new Rezervacija
            {
                DatumRezervacije = DateTime.Now.AddDays(-2),
                Status = (int)RezervacijaStatus.Aktivna,
                Knjiga = _knjiga5,
                Clan = clan2
            };

            _reza9 = new Rezervacija
            {
                DatumRezervacije = DateTime.Now.AddDays(-30),
                Status = (int)RezervacijaStatus.Realizovana,
                DatumRealizacije = DateTime.Now.AddDays(-29),
                Knjiga = _knjiga1,
                Clan = clan1
            };

            _reza10 = new Rezervacija
            {
                DatumRezervacije = DateTime.Now.AddDays(-20),
                Status = (int)RezervacijaStatus.Otkazana,
                DatumOtkazivanja = DateTime.Now.AddDays(-19),
                Knjiga = _knjiga2,
                Clan = clan4
            };

            clan1.Rezervacije.AddRange(new[] { _reza1, _reza3, _reza7, _reza9 });
            clan2.Rezervacije.AddRange(new[] { _reza2, _reza4, _reza8 });
            clan3.Rezervacije.Add(_reza5);
            clan4.Rezervacije.Add(_reza10);

            _context.Zanrovi.Add(zanr);
            _context.Autori.Add(autor);
            _context.Knjige.AddRange(_knjiga1, _knjiga2, _knjiga3, _knjiga4, _knjiga5);
            _context.Primerci.AddRange(primerak1, _primerak2, _primerak3, primerak4, _primerak5, _primerak6);
            _context.Clanovi.AddRange(clan1, clan2, clan3, clan4);
            _context.Iznajmljivanja.AddRange(iznajmljivanje1, iznajmljivanje2);
            _context.Rezervacije.AddRange(_reza1, _reza2, _reza3, _reza4, _reza5, _reza7, _reza8, _reza9, _reza10);

            _context.SaveChanges();

            _controller = new RezervacijaController(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        // ----------------- PreuzmiSveRezervacije -----------------

        [Test(Description = "PreuzmiSveRezervacije vraća sve rezervacije iz baze")]
        public async Task PreuzmiSveRezervacije_VracaSveRezervacije_ReturnsOk()
        {
            var result = await _controller.PreuzmiSveRezervacije();
            Assert.That(result, Is.TypeOf<OkObjectResult>());

            var ok = result as OkObjectResult;
            var lista = ok!.Value as System.Collections.IEnumerable;
            CollectionAssert.IsNotEmpty(lista);
            Assert.That(lista!.Cast<object>().Count(), Is.EqualTo(_context.Rezervacije.Count()));
        }

        [Test(Description = "PreuzmiSveRezervacije sadrži podatke o knjizi, članu i statusu")]
        public async Task PreuzmiSveRezervacije_Detalji_KnjigaClanStatus()
        {
            var result = await _controller.PreuzmiSveRezervacije();
            var ok = result as OkObjectResult;

            var json = System.Text.Json.JsonSerializer.Serialize(ok!.Value);
            var doc = System.Text.Json.JsonDocument.Parse(json);
            var prvi = doc.RootElement[0];

            Assert.That(prvi.GetProperty("Status").GetString(), Is.Not.Null.And.Not.Empty);

            var knjiga = prvi.GetProperty("Knjiga");
            Assert.That(knjiga.GetProperty("Naziv").GetString(), Is.Not.Null.And.Not.Empty);
            Assert.That(knjiga.GetProperty("ISBN").GetString(), Is.Not.Null.And.Not.Empty);

            var clan = prvi.GetProperty("Clan");
            Assert.That(clan.GetProperty("BrojClanskeKarte").GetInt32(), Is.GreaterThan(0));
            Assert.That(clan.GetProperty("ImePrezime").GetString(), Is.Not.Null.And.Not.Empty);
        }

        [Test(Description = "PreuzmiSveRezervacije vraća praznu listu kada nema rezervacija")]
        public async Task PreuzmiSveRezervacije_NemaRezervacija_VracaPraznuListu()
        {
            _context.Rezervacije.RemoveRange(_context.Rezervacije);
            await _context.SaveChangesAsync();

            var result = await _controller.PreuzmiSveRezervacije();
            var ok = result as OkObjectResult;
            var lista = ok!.Value as System.Collections.IEnumerable;
            CollectionAssert.IsEmpty(lista);
        }

        // ----------------- PreuzmiAktivne / Spremne / Po statusu -----------------

        [Test(Description = "PreuzmiAktivneRezervacije vraća aktivne i spremne rezervacije")]
        public async Task PreuzmiAktivneRezervacije_VracaAktivneISpremne()
        {
            var result = await _controller.PreuzmiAktivneRezervacije();
            var ok = result as OkObjectResult;

            var json = System.Text.Json.JsonSerializer.Serialize(ok!.Value);
            var doc = System.Text.Json.JsonDocument.Parse(json);
            var lista = doc.RootElement;

            Assert.That(lista.GetArrayLength(), Is.EqualTo(6));
            foreach (var item in lista.EnumerateArray())
            {
                var status = item.GetProperty("Status").GetString();
                Assert.That(status, Is.EqualTo("Aktivna").Or.EqualTo("Spremna"));
            }
        }

        [Test(Description = "PreuzmiSpremneRezervacije vraća samo rezervacije spremne za preuzimanje")]
        public async Task PreuzmiSpremneRezervacije_VracaSamoSpremne()
        {
            var result = await _controller.PreuzmiSpremneRezervacije();
            var ok = result as OkObjectResult;

            var json = System.Text.Json.JsonSerializer.Serialize(ok!.Value);
            var doc = System.Text.Json.JsonDocument.Parse(json);
            var lista = doc.RootElement;

            Assert.That(lista.GetArrayLength(), Is.EqualTo(3));
            foreach (var item in lista.EnumerateArray())
                Assert.That(item.GetProperty("Status").GetString(), Is.EqualTo("Spremna"));
        }

        [Test(Description = "PreuzmiRezervacijePoStatusu sa nevalidnim statusom vraća BadRequest")]
        public async Task PreuzmiRezervacijePoStatusu_NevalidanStatus_BadRequest()
        {
            var result = await _controller.PreuzmiRezervacijePoStatusu("Nepostojeci");
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test(Description = "PreuzmiRezervacijePoStatusu vraća rezervacije traženog statusa")]
        public async Task PreuzmiRezervacijePoStatusu_Aktivna_VracaListu()
        {
            var result = await _controller.PreuzmiRezervacijePoStatusu("Aktivna");
            var ok = result as OkObjectResult;

            var json = System.Text.Json.JsonSerializer.Serialize(ok!.Value);
            var doc = System.Text.Json.JsonDocument.Parse(json);
            var lista = doc.RootElement;

            Assert.That(lista.GetArrayLength(), Is.EqualTo(3));
            foreach (var item in lista.EnumerateArray())
                Assert.That(item.GetProperty("Status").GetString(), Is.EqualTo("Aktivna"));
        }

        // ----------------- PreuzmiRezervacijeClana / Knjige -----------------

        [Test(Description = "PreuzmiRezervacijeClana vraća rezervacije postojećeg člana")]
        public async Task PreuzmiRezervacijeClana_PostojeciClan_VracaListu()
        {
            var result = await _controller.PreuzmiRezervacijeClana(1001);
            var ok = result as OkObjectResult;

            var json = System.Text.Json.JsonSerializer.Serialize(ok!.Value);
            var doc = System.Text.Json.JsonDocument.Parse(json);
            var lista = doc.RootElement;

            Assert.That(lista.GetArrayLength(), Is.EqualTo(4));
            foreach (var item in lista.EnumerateArray())
                Assert.That(item.GetProperty("Clan").GetProperty("BrojClanskeKarte").GetInt32(), Is.EqualTo(1001));
        }

        [Test(Description = "PreuzmiRezervacijeClana vraća poruku kada član nema rezervacija")]
        public async Task PreuzmiRezervacijeClana_NemaRezervacija_VracaPoruku()
        {
            var clan = new Clan
            {
                BrojClanskeKarte = 9999,
                ImePrezime = "Bez Rezervacija",
                Email = "bez@mail.com",
                Telefon = "0600000000",
                DatumUclanjenja = DateTime.Now.AddMonths(-1),
                ClanarinaVaziDo = DateTime.Now.AddMonths(6),
                BesplatnaClanarina = "Ne"
            };
            _context.Clanovi.Add(clan);
            await _context.SaveChangesAsync();

            var result = await _controller.PreuzmiRezervacijeClana(clan.BrojClanskeKarte);
            var ok = result as OkObjectResult;
            Assert.That(ok!.Value, Is.EqualTo("Član trenutno nema rezervacija."));
        }

        [Test(Description = "PreuzmiRezervacijeClana vraća NotFound za nepostojećeg člana")]
        public async Task PreuzmiRezervacijeClana_NepostojeciClan_NotFound()
        {
            var result = await _controller.PreuzmiRezervacijeClana(8888);
            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test(Description = "PreuzmiRezervacijeClana vraća BadRequest za nevalidan broj članske karte")]
        public async Task PreuzmiRezervacijeClana_NevalidanBroj_BadRequest()
        {
            var result = await _controller.PreuzmiRezervacijeClana(0);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test(Description = "PreuzmiRezervacijeKnjige vraća rezervacije za datu knjigu")]
        public async Task PreuzmiRezervacijeKnjige_PostojecaKnjiga_VracaListu()
        {
            var result = await _controller.PreuzmiRezervacijeKnjige("1234567890");
            var ok = result as OkObjectResult;

            var json = System.Text.Json.JsonSerializer.Serialize(ok!.Value);
            var doc = System.Text.Json.JsonDocument.Parse(json);
            var lista = doc.RootElement;

            Assert.That(lista.GetArrayLength(), Is.EqualTo(3));
            foreach (var item in lista.EnumerateArray())
                Assert.That(item.GetProperty("Knjiga").GetProperty("ISBN").GetString(), Is.EqualTo("1234567890"));
        }

        [Test(Description = "PreuzmiRezervacijeKnjige vraća BadRequest za nevalidan ISBN")]
        public async Task PreuzmiRezervacijeKnjige_NevalidanIsbn_BadRequest()
        {
            var result = await _controller.PreuzmiRezervacijeKnjige("abc");
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test(Description = "PreuzmiRezervacijeKnjige vraća NotFound kada knjiga ne postoji")]
        public async Task PreuzmiRezervacijeKnjige_NepostojecaKnjiga_NotFound()
        {
            var result = await _controller.PreuzmiRezervacijeKnjige("9999999999");
            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
        }

        // ----------------- PreuzmiRezervaciju / Broj aktivnih -----------------

        [Test(Description = "PreuzmiRezervaciju vraća rezervaciju po ID-u")]
        public async Task PreuzmiRezervaciju_Postojeca_VracaRezervaciju()
        {
            var result = await _controller.PreuzmiRezervaciju(_reza1.Id);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var json = System.Text.Json.JsonSerializer.Serialize(ok!.Value);
            var doc = System.Text.Json.JsonDocument.Parse(json);

            Assert.That(doc.RootElement.GetProperty("Id").GetInt32(), Is.EqualTo(_reza1.Id));
            Assert.That(doc.RootElement.GetProperty("Status").GetString(), Is.EqualTo("Aktivna"));
        }

        [Test(Description = "PreuzmiRezervaciju vraća NotFound za nepostojeći ID")]
        public async Task PreuzmiRezervaciju_Nepostojeca_NotFound()
        {
            var result = await _controller.PreuzmiRezervaciju(99999);
            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test(Description = "PreuzmiRezervaciju vraća BadRequest za nevalidan ID")]
        public async Task PreuzmiRezervaciju_NevalidanId_BadRequest()
        {
            var result = await _controller.PreuzmiRezervaciju(0);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test(Description = "BrojAktivnihRezervacija vraća tačan broj aktivnih i spremnih rezervacija")]
        public async Task BrojAktivnihRezervacija_VracaTacanBroj()
        {
            var result = await _controller.BrojAktivnihRezervacija("1234567890");
            var ok = result as OkObjectResult;

            var data = JObject.FromObject(ok!.Value!);
            Assert.That((int)data["BrojAktivnihRezervacija"]!, Is.EqualTo(2));
        }

        // ----------------- DodajRezervaciju -----------------

        [Test(Description = "DodajRezervaciju sa slobodnim primerkom odmah postaje spremna i rezerviše primerak")]
        public async Task DodajRezervaciju_SlobodanPrimerak_StatusSpremna()
        {
            var dto = new DodavanjeRezervacijeDTO
            {
                KnjigaISBN = "0987654321",
                ClanBrojClanskeKarte = 1002
            };

            var result = await _controller.DodajRezervaciju(dto);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var data = JObject.FromObject(ok!.Value!);
            Assert.That((string)data["Status"]!, Is.EqualTo("Spremna"));
            Assert.That((int)data["PozicijaNaListi"]!, Is.EqualTo(2));

            var rezervacija = await _context.Rezervacije
                .FirstAsync(r => r.Clan!.BrojClanskeKarte == 1002 && r.Knjiga!.ISBN == "0987654321");
            Assert.That(rezervacija.Status, Is.EqualTo((int)RezervacijaStatus.Spremna));
            Assert.That(rezervacija.Primerak, Is.Not.Null);
            Assert.That(rezervacija.Primerak!.Status, Is.EqualTo((int)StatusPrimerka.Rezervisano));
        }

        [Test(Description = "DodajRezervaciju ne preskače postojeće aktivne rezervacije u redu čekanja")]
        public async Task DodajRezervaciju_PostojecaAktivnaRezervacija_NeDodeljujeSlobodanPrimerak()
        {
            var clan3 = await _context.Clanovi.FirstAsync(c => c.BrojClanskeKarte == 1003);
            var knjiga2 = await _context.Knjige.FirstAsync(k => k.ISBN == "0987654321");

            _context.Rezervacije.Add(new Rezervacija
            {
                DatumRezervacije = DateTime.Now.AddDays(-1),
                Status = (int)RezervacijaStatus.Aktivna,
                Knjiga = knjiga2,
                Clan = clan3
            });
            await _context.SaveChangesAsync();

            var dto = new DodavanjeRezervacijeDTO
            {
                KnjigaISBN = "0987654321",
                ClanBrojClanskeKarte = 1002
            };

            var result = await _controller.DodajRezervaciju(dto);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var data = JObject.FromObject(ok!.Value!);
            Assert.That((string)data["Status"]!, Is.EqualTo("Aktivna"));

            var primerak = await _context.Primerci.FirstAsync(p => p.ID == _primerak3.ID);
            Assert.That(primerak.Status, Is.EqualTo((int)StatusPrimerka.Dostupno));
        }

        [Test(Description = "DodajRezervaciju bez slobodnog primerka ostaje aktivna na listi čekanja")]
        public async Task DodajRezervaciju_NemaSlobodnogPrimerka_StatusAktivna()
        {
            var dto = new DodavanjeRezervacijeDTO
            {
                KnjigaISBN = "1112223334",
                ClanBrojClanskeKarte = 1003
            };

            var result = await _controller.DodajRezervaciju(dto);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var data = JObject.FromObject(ok!.Value!);
            Assert.That((string)data["Status"]!, Is.EqualTo("Aktivna"));
            Assert.That((int)data["PozicijaNaListi"]!, Is.EqualTo(1));

            var rezervacija = await _context.Rezervacije
                .FirstAsync(r => r.Clan!.BrojClanskeKarte == 1003 && r.Knjiga!.ISBN == "1112223334");
            Assert.That(rezervacija.Status, Is.EqualTo((int)RezervacijaStatus.Aktivna));
            Assert.That(rezervacija.Primerak, Is.Null);
        }

        [Test(Description = "DodajRezervaciju sa nevalidnim ISBN-om vraća BadRequest")]
        public async Task DodajRezervaciju_NevalidanIsbn_BadRequest()
        {
            var dto = new DodavanjeRezervacijeDTO
            {
                KnjigaISBN = "abc",
                ClanBrojClanskeKarte = 1001
            };

            var result = await _controller.DodajRezervaciju(dto);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test(Description = "DodajRezervaciju vraća NotFound kada knjiga ne postoji")]
        public async Task DodajRezervaciju_NepostojecaKnjiga_NotFound()
        {
            var dto = new DodavanjeRezervacijeDTO
            {
                KnjigaISBN = "9999999999",
                ClanBrojClanskeKarte = 1001
            };

            var result = await _controller.DodajRezervaciju(dto);
            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test(Description = "DodajRezervaciju vraća NotFound kada član ne postoji")]
        public async Task DodajRezervaciju_NepostojeciClan_NotFound()
        {
            var dto = new DodavanjeRezervacijeDTO
            {
                KnjigaISBN = "1112223334",
                ClanBrojClanskeKarte = 9999
            };

            var result = await _controller.DodajRezervaciju(dto);
            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test(Description = "DodajRezervaciju vraća BadRequest kada je članarina istekla")]
        public async Task DodajRezervaciju_IsteklaClanarina_BadRequest()
        {
            var dto = new DodavanjeRezervacijeDTO
            {
                KnjigaISBN = "1112223334",
                ClanBrojClanskeKarte = 1004
            };

            var result = await _controller.DodajRezervaciju(dto);
            var bad = result as BadRequestObjectResult;
            Assert.That(bad, Is.Not.Null);
            Assert.That(bad!.Value, Is.EqualTo("Članarina je istekla!"));
        }

        [Test(Description = "DodajRezervaciju vraća BadRequest kada član već ima aktivnu rezervaciju za knjigu")]
        public async Task DodajRezervaciju_Duplikat_BadRequest()
        {
            var dto = new DodavanjeRezervacijeDTO
            {
                KnjigaISBN = "1234567890",
                ClanBrojClanskeKarte = 1002
            };

            var result = await _controller.DodajRezervaciju(dto);
            var bad = result as BadRequestObjectResult;
            Assert.That(bad, Is.Not.Null);
            Assert.That(bad!.Value, Is.EqualTo("Član već ima aktivnu rezervaciju za ovu knjigu!"));
        }

        [Test(Description = "DodajRezervaciju vraća BadRequest kada član već ima iznajmljen primerak iste knjige")]
        public async Task DodajRezervaciju_ClanVecImaKnjigu_BadRequest()
        {
            var dto = new DodavanjeRezervacijeDTO
            {
                KnjigaISBN = "1234567890",
                ClanBrojClanskeKarte = 1003
            };

            var result = await _controller.DodajRezervaciju(dto);
            var bad = result as BadRequestObjectResult;
            Assert.That(bad, Is.Not.Null);
            Assert.That(bad!.Value, Is.EqualTo("Član već ima iznajmljen primerak ove knjige!"));
        }

        [Test(Description = "DodajRezervaciju vraća BadRequest kada DTO nije poslat")]
        public async Task DodajRezervaciju_NullDto_BadRequest()
        {
            var result = await _controller.DodajRezervaciju(null!);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        // ----------------- OtkaziRezervaciju -----------------

        [Test(Description = "OtkaziRezervaciju uspešno otkazuje aktivnu rezervaciju")]
        public async Task OtkaziRezervaciju_Aktivna_Uspesno()
        {
            var result = await _controller.OtkaziRezervaciju(_reza1.Id);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var rezervacija = await _context.Rezervacije.FirstAsync(r => r.Id == _reza1.Id);
            Assert.That(rezervacija.Status, Is.EqualTo((int)RezervacijaStatus.Otkazana));
            Assert.That(rezervacija.DatumOtkazivanja, Is.Not.Null);
        }

        [Test(Description = "OtkaziRezervaciju spremne rezervacije dodeljuje primerak sledećem članu")]
        public async Task OtkaziRezervaciju_Spremna_DodeljujeSledecu()
        {
            var result = await _controller.OtkaziRezervaciju(_reza7.Id);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var otkazana = await _context.Rezervacije.FirstAsync(r => r.Id == _reza7.Id);
            Assert.That(otkazana.Status, Is.EqualTo((int)RezervacijaStatus.Otkazana));
            Assert.That(otkazana.Primerak, Is.Null);

            var sledeca = await _context.Rezervacije.FirstAsync(r => r.Id == _reza8.Id);
            Assert.That(sledeca.Status, Is.EqualTo((int)RezervacijaStatus.Spremna));
            Assert.That(sledeca.Primerak, Is.Not.Null);

            var primerak = await _context.Primerci.FirstAsync(p => p.ID == _primerak6.ID);
            Assert.That(primerak.Status, Is.EqualTo((int)StatusPrimerka.Rezervisano));
        }

        [Test(Description = "OtkaziRezervaciju vraća BadRequest za već realizovanu rezervaciju")]
        public async Task OtkaziRezervaciju_Realizovana_BadRequest()
        {
            var result = await _controller.OtkaziRezervaciju(_reza9.Id);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test(Description = "OtkaziRezervaciju vraća NotFound za nepostojeću rezervaciju")]
        public async Task OtkaziRezervaciju_Nepostojeca_NotFound()
        {
            var result = await _controller.OtkaziRezervaciju(99999);
            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
        }

        // ----------------- RealizujRezervaciju -----------------

        [Test(Description = "RealizujRezervaciju spremne rezervacije kreira iznajmljivanje i menja statuse")]
        public async Task RealizujRezervaciju_Spremna_KreiraIznajmljivanje()
        {
            var result = await _controller.RealizujRezervaciju(_reza3.Id);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var rezervacija = await _context.Rezervacije.FirstAsync(r => r.Id == _reza3.Id);
            Assert.That(rezervacija.Status, Is.EqualTo((int)RezervacijaStatus.Realizovana));
            Assert.That(rezervacija.DatumRealizacije, Is.Not.Null);

            var primerak = await _context.Primerci.FirstAsync(p => p.ID == _primerak2.ID);
            Assert.That(primerak.Status, Is.EqualTo((int)StatusPrimerka.Iznajmljeno));

            var iznajmljivanje = await _context.Iznajmljivanja
                .FirstOrDefaultAsync(i => i.Primerak!.ID == _primerak2.ID && i.DatumVracanja == null);
            Assert.That(iznajmljivanje, Is.Not.Null);
            Assert.That(iznajmljivanje!.Clan!.BrojClanskeKarte, Is.EqualTo(1001));
        }

        [Test(Description = "RealizujRezervaciju vraća BadRequest kada rezervacija nije spremna")]
        public async Task RealizujRezervaciju_Aktivna_BadRequest()
        {
            var result = await _controller.RealizujRezervaciju(_reza1.Id);
            var bad = result as BadRequestObjectResult;
            Assert.That(bad, Is.Not.Null);
        }

        [Test(Description = "RealizujRezervaciju vraća BadRequest za već realizovanu rezervaciju")]
        public async Task RealizujRezervaciju_VecRealizovana_BadRequest()
        {
            var result = await _controller.RealizujRezervaciju(_reza9.Id);
            var bad = result as BadRequestObjectResult;
            Assert.That(bad, Is.Not.Null);
            Assert.That(bad!.Value, Is.EqualTo("Rezervacija je već realizovana!"));
        }

        [Test(Description = "RealizujRezervaciju vraća NotFound za nepostojeću rezervaciju")]
        public async Task RealizujRezervaciju_Nepostojeca_NotFound()
        {
            var result = await _controller.RealizujRezervaciju(99999);
            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
        }

        // ----------------- Automatsko oslobađanje isteklih rezervacija -----------------

        [Test(Description = "PreuzmiSveRezervacije automatski označava isteklu rezervaciju i dodeljuje primerak sledećem")]
        public async Task PreuzmiSveRezervacije_IsteklaRezervacija_OslobadjaPrimerak()
        {
            var rezultat = await _controller.PreuzmiSveRezervacije();
            Assert.That(rezultat, Is.TypeOf<OkObjectResult>());

            var istekla = await _context.Rezervacije.FirstAsync(r => r.Id == _reza4.Id);
            Assert.That(istekla.Status, Is.EqualTo((int)RezervacijaStatus.Istekla));
            Assert.That(istekla.Primerak, Is.Null);

            var sledeca = await _context.Rezervacije.FirstAsync(r => r.Id == _reza5.Id);
            Assert.That(sledeca.Status, Is.EqualTo((int)RezervacijaStatus.Spremna));
            Assert.That(sledeca.Primerak, Is.Not.Null);
            Assert.That(sledeca.RokZaPreuzimanje, Is.Not.Null);

            var primerak = await _context.Primerci.FirstAsync(p => p.ID == _primerak5.ID);
            Assert.That(primerak.Status, Is.EqualTo((int)StatusPrimerka.Rezervisano));
        }

        // ----------------- IzbrisiRezervaciju -----------------

        [Test(Description = "IzbrisiRezervaciju vraća BadRequest za aktivnu rezervaciju")]
        public async Task IzbrisiRezervaciju_Aktivna_BadRequest()
        {
            var result = await _controller.IzbrisiRezervaciju(_reza1.Id);
            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
        }

        [Test(Description = "IzbrisiRezervaciju uspešno briše otkazanu rezervaciju")]
        public async Task IzbrisiRezervaciju_Otkazana_Uspesno()
        {
            var result = await _controller.IzbrisiRezervaciju(_reza10.Id);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo("Rezervacija je uspešno izbrisana."));

            var postoji = await _context.Rezervacije.AnyAsync(r => r.Id == _reza10.Id);
            Assert.That(postoji, Is.False);
        }

        [Test(Description = "IzbrisiRezervaciju vraća NotFound za nepostojeću rezervaciju")]
        public async Task IzbrisiRezervaciju_Nepostojeca_NotFound()
        {
            var result = await _controller.IzbrisiRezervaciju(99999);
            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
        }
    }
}
