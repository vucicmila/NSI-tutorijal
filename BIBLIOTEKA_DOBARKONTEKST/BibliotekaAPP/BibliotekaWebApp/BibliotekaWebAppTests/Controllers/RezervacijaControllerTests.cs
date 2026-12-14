using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BibliotekaWebApp.Controllers;
using BibliotekaWebApp.Utils;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using NUnit.Framework;

namespace BibliotekaWebAppTests.Controllers
{
    [TestFixture]
    public class RezervacijaControllerTests
    {
        private BibliotekaContext _context = null!;
        private RezervacijaController _controller = null!;

        private Knjiga _knjiga = null!;
        private Primerak _primerak = null!;
        private Clan _clan = null!;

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
                ImePrezime = "Ivo Andrić",
                DatumRodjenja = new DateTime(1892, 10, 9),
                DrzavaRodjenja = "Bosna i Hercegovina"
            };

            _knjiga = new Knjiga
            {
                Naziv = "Na Drini ćuprija",
                ISBN = "9788650500011",
                GodinaIzdavanja = 1945,
                Jezik = "Srpski",
                Zanr = zanr,
                Autor = autor,
                PrimerciKnjige = new List<Primerak>()
            };

            _primerak = new Primerak
            {
                InventarskiBroj = "5001",
                DatumNabavke = DateTime.Now.AddMonths(-6),
                Status = (int)StatusPrimerka.Iznajmljeno,
                Knjiga = _knjiga,
                Iznajmljivanja = new List<Iznajmljivanje>()
            };

            _knjiga.PrimerciKnjige.Add(_primerak);

            _clan = new Clan
            {
                BrojClanskeKarte = 2001,
                ImePrezime = "Marko Marković",
                Email = "marko@mail.com",
                Telefon = "0612345678",
                DatumUclanjenja = DateTime.Now.AddYears(-1),
                ClanarinaVaziDo = DateTime.Now.AddMonths(3),
                BesplatnaClanarina = "Ne",
                Iznajmljivanja = new List<Iznajmljivanje>(),
                Rezervacije = new List<Rezervacija>()
            };

            _context.Zanrovi.Add(zanr);
            _context.Autori.Add(autor);
            _context.Knjige.Add(_knjiga);
            _context.Primerci.Add(_primerak);
            _context.Clanovi.Add(_clan);
            _context.SaveChanges();

            _controller = new RezervacijaController(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        private KreiranjeRezervacijeDTO ValidanZahtev()
        {
            return new KreiranjeRezervacijeDTO
            {
                BrojClanskeKarte = 2001,
                Telefon = "0612345678"
            };
        }

        private Rezervacija DodajRezervaciju(
            Clan clan,
            StatusRezervacije status,
            DateTime? datumRezervacije = null)
        {
            var rezervacija = new Rezervacija
            {
                ClanID = clan.Id,
                Clan = clan,
                KnjigaID = _knjiga.ID,
                Knjiga = _knjiga,
                DatumRezervacije = datumRezervacije ?? DateTime.Now,
                Status = status
            };

            _context.Rezervacije.Add(rezervacija);
            _context.SaveChanges();

            return rezervacija;
        }

        private Clan DodajClana(int brojKarte, string telefon, DateTime clanarinaVaziDo)
        {
            var clan = new Clan
            {
                BrojClanskeKarte = brojKarte,
                ImePrezime = $"Član {brojKarte}",
                Email = $"clan{brojKarte}@mail.com",
                Telefon = telefon,
                DatumUclanjenja = DateTime.Now.AddYears(-1),
                ClanarinaVaziDo = clanarinaVaziDo,
                BesplatnaClanarina = "Ne",
                Iznajmljivanja = new List<Iznajmljivanje>(),
                Rezervacije = new List<Rezervacija>()
            };

            _context.Clanovi.Add(clan);
            _context.SaveChanges();

            return clan;
        }

        [Test]
        public async Task KreirajRezervaciju_KadaNemaDostupnihPrimeraka_Vraca201()
        {
            var result = await _controller.KreirajRezervaciju(_knjiga.ISBN!, ValidanZahtev());

            var objectResult = result as ObjectResult;
            Assert.That(objectResult, Is.Not.Null);
            Assert.That(objectResult!.StatusCode, Is.EqualTo(201));

            var rezervacija = await _context.Rezervacije.SingleAsync();
            Assert.That(rezervacija.Status, Is.EqualTo(StatusRezervacije.NaCekanju));
            Assert.That(rezervacija.ClanID, Is.EqualTo(_clan.Id));
            Assert.That(rezervacija.KnjigaID, Is.EqualTo(_knjiga.ID));

            var dto = objectResult.Value as RezervacijaDTO;
            Assert.That(dto, Is.Not.Null);
            Assert.That(dto!.KnjigaIsbn, Is.EqualTo(_knjiga.ISBN));
            Assert.That(dto.Telefon, Is.EqualTo(_clan.Telefon));
            Assert.That(dto.Status, Is.EqualTo("NaCekanju"));
        }

        [Test]
        public async Task KreirajRezervaciju_KadaKnjigaImaDostupnihPrimeraka_Vraca400()
        {
            _primerak.Status = (int)StatusPrimerka.Dostupno;
            await _context.SaveChangesAsync();

            var result = await _controller.KreirajRezervaciju(_knjiga.ISBN!, ValidanZahtev());

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            Assert.That(await _context.Rezervacije.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task KreirajRezervaciju_KadaJeTelefonPogresan_Vraca400()
        {
            var zahtev = ValidanZahtev();
            zahtev.Telefon = "0699999999";

            var result = await _controller.KreirajRezervaciju(_knjiga.ISBN!, zahtev);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            Assert.That(await _context.Rezervacije.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task KreirajRezervaciju_KadaJeClanarinaIstekla_Vraca400()
        {
            _clan.ClanarinaVaziDo = DateTime.Today.AddDays(-1);
            await _context.SaveChangesAsync();

            var result = await _controller.KreirajRezervaciju(_knjiga.ISBN!, ValidanZahtev());

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            Assert.That(await _context.Rezervacije.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task KreirajRezervaciju_KadaClanarinaVaziDanas_DozvoljavaRezervaciju()
        {
            _clan.ClanarinaVaziDo = DateTime.Today;
            await _context.SaveChangesAsync();

            var result = await _controller.KreirajRezervaciju(_knjiga.ISBN!, ValidanZahtev());

            var objectResult = result as ObjectResult;
            Assert.That(objectResult?.StatusCode, Is.EqualTo(201));
        }

        [Test]
        public async Task KreirajRezervaciju_KadaClanImaPrekoracenje_Vraca400()
        {
            _context.Iznajmljivanja.Add(new Iznajmljivanje
            {
                DatumIznajmljivanja = DateTime.Now.AddDays(-20),
                RokZaVracanje = DateTime.Now.AddDays(-5),
                DatumVracanja = null,
                Clan = _clan,
                Primerak = _primerak
            });
            await _context.SaveChangesAsync();

            var result = await _controller.KreirajRezervaciju(_knjiga.ISBN!, ValidanZahtev());

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            Assert.That(await _context.Rezervacije.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task KreirajRezervaciju_KadaClanVecImaAktivnuRezervaciju_Vraca400()
        {
            DodajRezervaciju(_clan, StatusRezervacije.NaCekanju);

            var result = await _controller.KreirajRezervaciju(_knjiga.ISBN!, ValidanZahtev());

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            Assert.That(await _context.Rezervacije.CountAsync(), Is.EqualTo(1));
        }

        [Test]
        public async Task KreirajRezervaciju_KadaJePrethodnaRealizovana_DozvoljavaNovu()
        {
            DodajRezervaciju(_clan, StatusRezervacije.Realizovana);

            var result = await _controller.KreirajRezervaciju(_knjiga.ISBN!, ValidanZahtev());

            var objectResult = result as ObjectResult;
            Assert.That(objectResult?.StatusCode, Is.EqualTo(201));
            Assert.That(await _context.Rezervacije.CountAsync(), Is.EqualTo(2));
        }

        [Test]
        public async Task PreuzmiSveRezervacije_VracaSveStatusE_Hronoloski()
        {
            var clan2 = DodajClana(2002, "0623456789", DateTime.Now.AddMonths(1));

            var novija = DodajRezervaciju(_clan, StatusRezervacije.NaCekanju, DateTime.Now.AddHours(-1));
            var starija = DodajRezervaciju(clan2, StatusRezervacije.Istekla, DateTime.Now.AddDays(-3));

            var result = await _controller.PreuzmiSveRezervacije();

            var okResult = result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);

            var lista = okResult!.Value as List<RezervacijaDTO>;
            Assert.That(lista, Is.Not.Null);
            Assert.That(lista!.Count, Is.EqualTo(2));
            Assert.That(lista[0].Id, Is.EqualTo(starija.Id));
            Assert.That(lista[1].Id, Is.EqualTo(novija.Id));
            Assert.That(lista.Select(r => r.Status), Does.Contain("NaCekanju"));
            Assert.That(lista.Select(r => r.Status), Does.Contain("Istekla"));
        }

        [Test]
        public async Task PreuzmiRezervaciju_KadaNePostoji_Vraca404()
        {
            var result = await _controller.PreuzmiRezervaciju(12345);

            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task RealizujRezervaciju_KadaJeSpremna_KreiraIznajmljivanje()
        {
            var rezervacija = DodajRezervaciju(_clan, StatusRezervacije.SpremnaZaPreuzimanje);
            rezervacija.PrimerakID = _primerak.ID;
            rezervacija.Primerak = _primerak;
            rezervacija.DatumSpremnosti = DateTime.Now;
            rezervacija.RokZaPreuzimanje = DateTime.Now.AddHours(72);
            _primerak.Status = (int)StatusPrimerka.Rezervisano;
            await _context.SaveChangesAsync();

            var result = await _controller.RealizujRezervaciju(rezervacija.Id);

            var okResult = result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);

            var dto = okResult!.Value as RealizovanaRezervacijaDTO;
            Assert.That(dto, Is.Not.Null);
            Assert.That(dto!.Status, Is.EqualTo("Realizovana"));
            Assert.That(dto.BrojClanskeKarte, Is.EqualTo(_clan.BrojClanskeKarte));
            Assert.That(dto.PrimerakInventarskiBroj, Is.EqualTo(_primerak.InventarskiBroj));

            var iznajmljivanje = await _context.Iznajmljivanja.SingleAsync();
            Assert.That(dto.IznajmljivanjeId, Is.EqualTo(iznajmljivanje.Id));
            Assert.That(iznajmljivanje.Clan!.Id, Is.EqualTo(_clan.Id));
            Assert.That(iznajmljivanje.Primerak!.ID, Is.EqualTo(_primerak.ID));
            Assert.That(iznajmljivanje.DatumVracanja, Is.Null);
            Assert.That(iznajmljivanje.RokZaVracanje, Is.GreaterThan(DateTime.Now.AddDays(13)));

            Assert.That(rezervacija.Status, Is.EqualTo(StatusRezervacije.Realizovana));
            Assert.That(rezervacija.DatumRealizacije, Is.Not.Null);
            Assert.That(_primerak.Status, Is.EqualTo((int)StatusPrimerka.Iznajmljeno));
        }

        [Test]
        public async Task RealizujRezervaciju_KadaNijeSpremna_Vraca400()
        {
            var rezervacija = DodajRezervaciju(_clan, StatusRezervacije.NaCekanju);

            var result = await _controller.RealizujRezervaciju(rezervacija.Id);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            Assert.That(await _context.Iznajmljivanja.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task RealizujRezervaciju_KadaJeRokIstekao_OslobadjaPrimerak()
        {
            var rezervacija = DodajRezervaciju(_clan, StatusRezervacije.SpremnaZaPreuzimanje);
            rezervacija.PrimerakID = _primerak.ID;
            rezervacija.Primerak = _primerak;
            rezervacija.DatumSpremnosti = DateTime.Now.AddHours(-80);
            rezervacija.RokZaPreuzimanje = DateTime.Now.AddHours(-8);
            _primerak.Status = (int)StatusPrimerka.Rezervisano;
            await _context.SaveChangesAsync();

            var result = await _controller.RealizujRezervaciju(rezervacija.Id);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            Assert.That(await _context.Iznajmljivanja.CountAsync(), Is.Zero);
            Assert.That(rezervacija.Status, Is.EqualTo(StatusRezervacije.Istekla));
            Assert.That(rezervacija.DatumIsteka, Is.Not.Null);
            Assert.That(_primerak.Status, Is.EqualTo((int)StatusPrimerka.Dostupno));
        }

        [Test]
        public async Task RealizujRezervaciju_KadaJeClanarinaIstekla_RezervacijaOstajeSpremna()
        {
            var rezervacija = DodajRezervaciju(_clan, StatusRezervacije.SpremnaZaPreuzimanje);
            rezervacija.PrimerakID = _primerak.ID;
            rezervacija.Primerak = _primerak;
            rezervacija.DatumSpremnosti = DateTime.Now;
            rezervacija.RokZaPreuzimanje = DateTime.Now.AddHours(72);
            _primerak.Status = (int)StatusPrimerka.Rezervisano;

            _clan.ClanarinaVaziDo = DateTime.Today.AddDays(-1);
            await _context.SaveChangesAsync();

            var result = await _controller.RealizujRezervaciju(rezervacija.Id);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            Assert.That(await _context.Iznajmljivanja.CountAsync(), Is.Zero);
            Assert.That(rezervacija.Status, Is.EqualTo(StatusRezervacije.SpremnaZaPreuzimanje));
            Assert.That(_primerak.Status, Is.EqualTo((int)StatusPrimerka.Rezervisano));
        }

        [Test]
        public async Task Obrada_DodeljujePrimerakNajstarijojRezervaciji()
        {
            var clan2 = DodajClana(2002, "0623456789", DateTime.Now.AddMonths(1));

            var novija = DodajRezervaciju(_clan, StatusRezervacije.NaCekanju, DateTime.Now.AddHours(-2));
            var starija = DodajRezervaciju(clan2, StatusRezervacije.NaCekanju, DateTime.Now.AddDays(-1));

            _primerak.Status = (int)StatusPrimerka.Dostupno;
            await _context.SaveChangesAsync();

            await RezervacijaProcessor.ObradiAsync(_context, DateTime.Now);

            Assert.That(starija.Status, Is.EqualTo(StatusRezervacije.SpremnaZaPreuzimanje));
            Assert.That(starija.PrimerakID, Is.EqualTo(_primerak.ID));
            Assert.That(starija.RokZaPreuzimanje, Is.Not.Null);
            Assert.That(
                starija.RokZaPreuzimanje!.Value,
                Is.EqualTo(starija.DatumSpremnosti!.Value.AddHours(72)));

            Assert.That(novija.Status, Is.EqualTo(StatusRezervacije.NaCekanju));
            Assert.That(novija.PrimerakID, Is.Null);
            Assert.That(_primerak.Status, Is.EqualTo((int)StatusPrimerka.Rezervisano));
        }

        [Test]
        public async Task Obrada_IsticeIstekluRezervacijuIDodeljujePrimerakSledecem()
        {
            var clan2 = DodajClana(2002, "0623456789", DateTime.Now.AddMonths(1));

            var istekla = DodajRezervaciju(_clan, StatusRezervacije.SpremnaZaPreuzimanje);
            istekla.PrimerakID = _primerak.ID;
            istekla.Primerak = _primerak;
            istekla.DatumSpremnosti = DateTime.Now.AddHours(-80);
            istekla.RokZaPreuzimanje = DateTime.Now.AddHours(-8);

            _primerak.Status = (int)StatusPrimerka.Rezervisano;

            var sledeca = DodajRezervaciju(clan2, StatusRezervacije.NaCekanju, DateTime.Now.AddHours(-1));

            await _context.SaveChangesAsync();

            await RezervacijaProcessor.ObradiAsync(_context, DateTime.Now);

            Assert.That(istekla.Status, Is.EqualTo(StatusRezervacije.Istekla));
            Assert.That(istekla.DatumIsteka, Is.Not.Null);
            Assert.That(sledeca.Status, Is.EqualTo(StatusRezervacije.SpremnaZaPreuzimanje));
            Assert.That(sledeca.PrimerakID, Is.EqualTo(_primerak.ID));
            Assert.That(_primerak.Status, Is.EqualTo((int)StatusPrimerka.Rezervisano));
        }

        [Test]
        public async Task Obrada_IsticeRezervacijuClanaSaIsteklomClanarinom()
        {
            var clan2 = DodajClana(2002, "0623456789", DateTime.Now.AddMonths(1));

            var nepodobna = DodajRezervaciju(_clan, StatusRezervacije.NaCekanju, DateTime.Now.AddDays(-2));
            _clan.ClanarinaVaziDo = DateTime.Today.AddDays(-1);

            var podobna = DodajRezervaciju(clan2, StatusRezervacije.NaCekanju, DateTime.Now.AddDays(-1));
            _primerak.Status = (int)StatusPrimerka.Dostupno;

            await _context.SaveChangesAsync();

            await RezervacijaProcessor.ObradiAsync(_context, DateTime.Now);

            Assert.That(nepodobna.Status, Is.EqualTo(StatusRezervacije.Istekla));
            Assert.That(podobna.Status, Is.EqualTo(StatusRezervacije.SpremnaZaPreuzimanje));
            Assert.That(podobna.PrimerakID, Is.EqualTo(_primerak.ID));
        }

        [Test]
        public async Task PromenaPrimerka_NeOslobadjaIznajmljenPrimerak()
        {
            _primerak.Status = (int)StatusPrimerka.Iznajmljeno;
            await _context.SaveChangesAsync();

            var primerakController = new PrimerakController(_context);
            var result = await primerakController.PromeniPrimerak(
                _primerak.InventarskiBroj!,
                new PrimerakDTO
                {
                    DatumNabavke = DateTime.Now.AddDays(-1),
                    URestauraciji = false,
                    KnjigaISBN = _knjiga.ISBN
                });

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(_primerak.Status, Is.EqualTo((int)StatusPrimerka.Iznajmljeno));
        }

        [Test]
        public async Task VracanjeIznajmljivanja_DodeljujePrimerakRezervaciji()
        {
            var clan2 = DodajClana(2002, "0623456789", DateTime.Now.AddMonths(1));

            var datumIznajmljivanja = DateTime.Now.AddDays(-2);
            var iznajmljivanje = new Iznajmljivanje
            {
                DatumIznajmljivanja = datumIznajmljivanja,
                RokZaVracanje = datumIznajmljivanja.AddDays(14),
                DatumVracanja = null,
                Primerak = _primerak,
                Clan = _clan
            };

            _context.Iznajmljivanja.Add(iznajmljivanje);
            var rezervacija = DodajRezervaciju(clan2, StatusRezervacije.NaCekanju);
            await _context.SaveChangesAsync();

            var iznajmljivanjeController = new IznajmljivanjeController(_context);
            var result = await iznajmljivanjeController.VratiIznajmljivanje(
                _primerak.InventarskiBroj!,
                _clan.BrojClanskeKarte,
                datumIznajmljivanja.ToString(
                    "dd.MM.yyyy. HH:mm",
                    System.Globalization.CultureInfo.InvariantCulture));

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            Assert.That(iznajmljivanje.DatumVracanja, Is.Not.Null);
            Assert.That(rezervacija.Status, Is.EqualTo(StatusRezervacije.SpremnaZaPreuzimanje));
            Assert.That(rezervacija.PrimerakID, Is.EqualTo(_primerak.ID));
            Assert.That(_primerak.Status, Is.EqualTo((int)StatusPrimerka.Rezervisano));
        }
    }
}
