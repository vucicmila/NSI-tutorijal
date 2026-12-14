using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using BibliotekaWebApp.Utils;

namespace BibliotekaWebApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RezervacijaController : ControllerBase
    {
        public BibliotekaContext Context { get; set; }

        private const int DaniZaPreuzimanje = RezervacijaUtils.DaniZaPreuzimanje;
        private const int DaniIznajmljivanja = RezervacijaUtils.DaniIznajmljivanja;
        private const int MaksimalanBrojAktivnihRezervacija = 5;

        public RezervacijaController(BibliotekaContext context)
        {
            Context = context;
        }

        [HttpGet]
        [Route("PreuzmiSveRezervacije")]
        public async Task<ActionResult> PreuzmiSveRezervacije()
        {
            try
            {
                await OslobodiIstekleRezervacijeAsync();

                var rezervacije = await RezervacijeSaDetaljima()
                    .OrderByDescending(r => r.DatumRezervacije)
                    .ThenBy(r => r.Id)
                    .ToListAsync();

                return Ok(await PripremiZaPrikazAsync(rezervacije));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("PreuzmiAktivneRezervacije")]
        public async Task<ActionResult> PreuzmiAktivneRezervacije()
        {
            try
            {
                await OslobodiIstekleRezervacijeAsync();

                var rezervacije = await RezervacijeSaDetaljima()
                    .Where(r => r.Status == (int)RezervacijaStatus.Aktivna ||
                                r.Status == (int)RezervacijaStatus.Spremna)
                    .OrderBy(r => r.Knjiga!.Naziv)
                    .ThenBy(r => r.DatumRezervacije)
                    .ThenBy(r => r.Id)
                    .ToListAsync();

                return Ok(await PripremiZaPrikazAsync(rezervacije));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("PreuzmiSpremneRezervacije")]
        public async Task<ActionResult> PreuzmiSpremneRezervacije()
        {
            try
            {
                await OslobodiIstekleRezervacijeAsync();

                var rezervacije = await RezervacijeSaDetaljima()
                    .Where(r => r.Status == (int)RezervacijaStatus.Spremna)
                    .OrderBy(r => r.RokZaPreuzimanje)
                    .ThenBy(r => r.Id)
                    .ToListAsync();

                return Ok(await PripremiZaPrikazAsync(rezervacije));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("PreuzmiRezervacijePoStatusu/{status}")]
        public async Task<ActionResult> PreuzmiRezervacijePoStatusu(string status)
        {
            if (!Enum.TryParse<RezervacijaStatus>(status, true, out var rezervacijaStatus))
                return BadRequest("Nevalidan status rezervacije!");

            try
            {
                await OslobodiIstekleRezervacijeAsync();

                var rezervacije = await RezervacijeSaDetaljima()
                    .Where(r => r.Status == (int)rezervacijaStatus)
                    .OrderByDescending(r => r.DatumRezervacije)
                    .ThenBy(r => r.Id)
                    .ToListAsync();

                return Ok(await PripremiZaPrikazAsync(rezervacije));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("PreuzmiRezervacijeClana/{brojClanskeKarte}")]
        public async Task<ActionResult> PreuzmiRezervacijeClana(int brojClanskeKarte)
        {
            if (brojClanskeKarte < 100 || brojClanskeKarte > 100000)
                return BadRequest("Broj članske karte nije validan.");

            try
            {
                await OslobodiIstekleRezervacijeAsync();

                var clan = await Context.Clanovi
                    .FirstOrDefaultAsync(c => c.BrojClanskeKarte == brojClanskeKarte);

                if (clan == null)
                    return NotFound($"Član sa brojem članske karte '{brojClanskeKarte}' ne postoji.");

                var rezervacije = await RezervacijeSaDetaljima()
                    .Where(r => r.Clan!.Id == clan.Id)
                    .OrderByDescending(r => r.DatumRezervacije)
                    .ThenBy(r => r.Id)
                    .ToListAsync();

                if (rezervacije.Count == 0)
                    return Ok("Član trenutno nema rezervacija.");

                return Ok(await PripremiZaPrikazAsync(rezervacije));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("PreuzmiRezervacijeKnjige/{isbn}")]
        public async Task<ActionResult> PreuzmiRezervacijeKnjige(string isbn)
        {
            if (!JeValidanIsbn(isbn))
                return BadRequest("ISBN nije ispravan!");

            try
            {
                await OslobodiIstekleRezervacijeAsync();

                var knjiga = await Context.Knjige
                    .FirstOrDefaultAsync(k => k.ISBN == isbn);

                if (knjiga == null)
                    return NotFound($"Knjiga sa ISBN-om '{isbn}' ne postoji.");

                var rezervacije = await RezervacijeSaDetaljima()
                    .Where(r => r.Knjiga!.ID == knjiga.ID)
                    .OrderBy(r => r.DatumRezervacije)
                    .ThenBy(r => r.Id)
                    .ToListAsync();

                if (rezervacije.Count == 0)
                    return Ok("Za datu knjigu trenutno nema rezervacija.");

                return Ok(await PripremiZaPrikazAsync(rezervacije));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("PreuzmiRezervaciju/{id}")]
        public async Task<ActionResult> PreuzmiRezervaciju(int id)
        {
            if (id <= 0)
                return BadRequest("ID rezervacije nije validan.");

            try
            {
                await OslobodiIstekleRezervacijeAsync();

                var rezervacija = await RezervacijeSaDetaljima()
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (rezervacija == null)
                    return NotFound("Rezervacija nije pronađena.");

                var prikaz = await PripremiZaPrikazAsync(new List<Rezervacija> { rezervacija });
                return Ok(prikaz.First());
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("BrojAktivnihRezervacija/{isbn}")]
        public async Task<ActionResult> BrojAktivnihRezervacija(string isbn)
        {
            if (!JeValidanIsbn(isbn))
                return BadRequest("ISBN nije ispravan!");

            try
            {
                await OslobodiIstekleRezervacijeAsync();

                var knjiga = await Context.Knjige
                    .FirstOrDefaultAsync(k => k.ISBN == isbn);

                if (knjiga == null)
                    return NotFound($"Knjiga sa ISBN-om '{isbn}' ne postoji.");

                var broj = await Context.Rezervacije
                    .CountAsync(r => r.Knjiga!.ID == knjiga.ID &&
                                     (r.Status == (int)RezervacijaStatus.Aktivna ||
                                      r.Status == (int)RezervacijaStatus.Spremna));

                return Ok(new { BrojAktivnihRezervacija = broj });
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("DodajRezervaciju")]
        public async Task<ActionResult> DodajRezervaciju([FromBody] DodavanjeRezervacijeDTO dto)
        {
            if (dto == null)
                return BadRequest("Podaci o rezervaciji nisu poslati.");

            if (!JeValidanIsbn(dto.KnjigaISBN))
                return BadRequest("ISBN nije ispravan!");

            if (dto.ClanBrojClanskeKarte == null)
                return BadRequest("Unesite broj članske karte!");

            if (dto.ClanBrojClanskeKarte < 100 || dto.ClanBrojClanskeKarte > 100000)
                return BadRequest("Nevalidan broj članske karte!");

            try
            {
                await OslobodiIstekleRezervacijeAsync();

                var knjiga = await Context.Knjige
                    .Include(k => k.PrimerciKnjige)
                    .FirstOrDefaultAsync(k => k.ISBN == dto.KnjigaISBN);

                if (knjiga == null)
                    return NotFound($"Knjiga sa ISBN-om '{dto.KnjigaISBN}' ne postoji!");

                var clan = await Context.Clanovi
                    .FirstOrDefaultAsync(c => c.BrojClanskeKarte == dto.ClanBrojClanskeKarte);

                if (clan == null)
                    return NotFound($"Član sa brojem članske karte '{dto.ClanBrojClanskeKarte}' ne postoji!");

                if (clan.ClanarinaVaziDo < DateTime.Today)
                    return BadRequest("Članarina je istekla!");

                bool imaPrekoracenih = await Context.Iznajmljivanja
                    .AnyAsync(i => i.Clan!.Id == clan.Id &&
                                   i.DatumVracanja == null &&
                                   i.RokZaVracanje < DateTime.Now);

                if (imaPrekoracenih)
                    return BadRequest("Član ima nevraćena iznajmljivanja sa prekoračenim rokom. Nije moguće napraviti novu rezervaciju.");

                bool imaIznajmljenuKnjigu = await Context.Iznajmljivanja
                    .AnyAsync(i => i.Clan!.Id == clan.Id &&
                                   i.DatumVracanja == null &&
                                   i.Primerak!.Knjiga!.ID == knjiga.ID);

                if (imaIznajmljenuKnjigu)
                    return BadRequest("Član već ima iznajmljen primerak ove knjige!");

                bool vecRezervisao = await Context.Rezervacije
                    .AnyAsync(r => r.Clan!.Id == clan.Id &&
                                   r.Knjiga!.ID == knjiga.ID &&
                                   (r.Status == (int)RezervacijaStatus.Aktivna ||
                                    r.Status == (int)RezervacijaStatus.Spremna));

                if (vecRezervisao)
                    return BadRequest("Član već ima aktivnu rezervaciju za ovu knjigu!");

                int brojAktivnih = await Context.Rezervacije
                    .CountAsync(r => r.Clan!.Id == clan.Id &&
                                     (r.Status == (int)RezervacijaStatus.Aktivna ||
                                      r.Status == (int)RezervacijaStatus.Spremna));

                if (brojAktivnih >= MaksimalanBrojAktivnihRezervacija)
                    return BadRequest($"Član ne može imati više od {MaksimalanBrojAktivnihRezervacija} aktivnih rezervacija!");

                var primerak = knjiga.PrimerciKnjige?
                    .Where(p => p.Status == (int)StatusPrimerka.Dostupno)
                    .OrderBy(p => p.InventarskiBroj)
                    .FirstOrDefault();

                // Poštuj red čekanja: novi zahtev ne sme preskočiti
                // postojeće aktivne rezervacije za istu knjigu.
                bool imaAktivnihZaKnjigu = await Context.Rezervacije
                    .AnyAsync(r => r.Knjiga!.ID == knjiga.ID &&
                                   r.Status == (int)RezervacijaStatus.Aktivna);

                if (imaAktivnihZaKnjigu)
                    primerak = null;

                var rezervacija = new Rezervacija
                {
                    DatumRezervacije = DateTime.Now,
                    Knjiga = knjiga,
                    Clan = clan,
                    Primerak = primerak,
                    Status = primerak == null
                        ? (int)RezervacijaStatus.Aktivna
                        : (int)RezervacijaStatus.Spremna,
                    RokZaPreuzimanje = primerak == null
                        ? null
                        : DateTime.Now.AddDays(DaniZaPreuzimanje)
                };

                if (primerak != null)
                    primerak.Status = (int)StatusPrimerka.Rezervisano;

                Context.Rezervacije.Add(rezervacija);
                await Context.SaveChangesAsync();

                int pozicija = await IzracunajPozicijuAsync(rezervacija);
                var status = ((RezervacijaStatus)rezervacija.Status).ToString();

                return Ok(new
                {
                    Poruka = "Rezervacija je uspešno dodata!",
                    RezervacijaID = rezervacija.Id,
                    Status = status,
                    PozicijaNaListi = pozicija,
                    RokZaPreuzimanje = rezervacija.RokZaPreuzimanje
                });
            }
            catch (Exception e)
            {
                return BadRequest($"Greška prilikom dodavanja rezervacije: {e.Message}");
            }
        }

        [HttpPut]
        [Route("OtkaziRezervaciju/{id}")]
        public async Task<ActionResult> OtkaziRezervaciju(int id)
        {
            if (id <= 0)
                return BadRequest("ID rezervacije nije validan.");

            try
            {
                await OslobodiIstekleRezervacijeAsync();

                var rezervacija = await Context.Rezervacije
                    .Include(r => r.Knjiga)
                    .Include(r => r.Clan)
                    .Include(r => r.Primerak)
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (rezervacija == null)
                    return NotFound("Rezervacija nije pronađena.");

                if (rezervacija.Status != (int)RezervacijaStatus.Aktivna &&
                    rezervacija.Status != (int)RezervacijaStatus.Spremna)
                {
                    return BadRequest("Samo aktivna rezervacija ili rezervacija spremna za preuzimanje može biti otkazana!");
                }

                var primerak = rezervacija.Primerak;
                var knjigaId = rezervacija.Knjiga!.ID;

                rezervacija.Status = (int)RezervacijaStatus.Otkazana;
                rezervacija.DatumOtkazivanja = DateTime.Now;
                rezervacija.RokZaPreuzimanje = null;
                rezervacija.Primerak = null;

                Rezervacija? sledeca = null;

                if (primerak != null)
                {
                    primerak.Status = (int)StatusPrimerka.Dostupno;
                    sledeca = await DodeliSledecuRezervacijuAsync(knjigaId, primerak);
                }

                await Context.SaveChangesAsync();

                return Ok(new
                {
                    Poruka = "Rezervacija je uspešno otkazana!",
                    SledecaRezervacijaID = sledeca?.Id
                });
            }
            catch (Exception e)
            {
                return BadRequest($"Greška prilikom otkazivanja rezervacije: {e.Message}");
            }
        }

        [HttpPut]
        [Route("RealizujRezervaciju/{id}")]
        public async Task<ActionResult> RealizujRezervaciju(int id)
        {
            if (id <= 0)
                return BadRequest("ID rezervacije nije validan.");

            try
            {
                await OslobodiIstekleRezervacijeAsync();

                var rezervacija = await Context.Rezervacije
                    .Include(r => r.Knjiga)
                    .Include(r => r.Clan)
                    .Include(r => r.Primerak)
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (rezervacija == null)
                    return NotFound("Rezervacija nije pronađena.");

                if (rezervacija.Status == (int)RezervacijaStatus.Realizovana)
                    return BadRequest("Rezervacija je već realizovana!");

                if (rezervacija.Status != (int)RezervacijaStatus.Spremna)
                    return BadRequest("Rezervacija nije spremna za preuzimanje. Primerak još uvek nije dostupan.");

                if (rezervacija.Primerak == null)
                    return BadRequest("Rezervacija nema dodeljen primerak. Nije moguće izvršiti realizaciju.");

                if (rezervacija.Primerak.Status != (int)StatusPrimerka.Rezervisano)
                    return BadRequest("Primerak dodeljen rezervaciji više nije u statusu rezervisanog.");

                var clan = rezervacija.Clan!;

                if (clan.ClanarinaVaziDo < DateTime.Today)
                    return BadRequest("Članarina je istekla!");

                bool imaPrekoracenih = await Context.Iznajmljivanja
                    .AnyAsync(i => i.Clan!.Id == clan.Id &&
                                   i.DatumVracanja == null &&
                                   i.RokZaVracanje < DateTime.Now);

                if (imaPrekoracenih)
                    return BadRequest("Član ima nevraćena iznajmljivanja sa prekoračenim rokom. Nije moguće realizovati rezervaciju.");

                bool vecIznajmljen = await Context.Iznajmljivanja
                    .AnyAsync(i => i.Primerak!.ID == rezervacija.Primerak.ID &&
                                   i.DatumVracanja == null);

                if (vecIznajmljen)
                    return BadRequest("Primerak je već iznajmljen i ne može se ponovo iznajmiti.");

                var iznajmljivanje = new Iznajmljivanje
                {
                    Primerak = rezervacija.Primerak,
                    Clan = clan,
                    DatumIznajmljivanja = DateTime.Now,
                    DatumVracanja = null,
                    RokZaVracanje = DateTime.Now.AddDays(DaniIznajmljivanja)
                };

                Context.Iznajmljivanja.Add(iznajmljivanje);

                rezervacija.Primerak.Status = (int)StatusPrimerka.Iznajmljeno;
                rezervacija.Status = (int)RezervacijaStatus.Realizovana;
                rezervacija.DatumRealizacije = DateTime.Now;
                rezervacija.RokZaPreuzimanje = null;

                await Context.SaveChangesAsync();

                return Ok(new
                {
                    Poruka = "Rezervacija je uspešno realizovana!",
                    IznajmljivanjeID = iznajmljivanje.Id,
                    RokZaVracanje = iznajmljivanje.RokZaVracanje
                });
            }
            catch (Exception e)
            {
                return BadRequest($"Greška prilikom realizacije rezervacije: {e.Message}");
            }
        }

        [HttpDelete]
        [Route("IzbrisiRezervaciju/{id}")]
        public async Task<ActionResult> IzbrisiRezervaciju(int id)
        {
            if (id <= 0)
                return BadRequest("ID rezervacije nije validan.");

            var rezervacija = await Context.Rezervacije
                .FirstOrDefaultAsync(r => r.Id == id);

            if (rezervacija == null)
                return NotFound("Rezervacija nije pronađena.");

            if (rezervacija.Status == (int)RezervacijaStatus.Aktivna ||
                rezervacija.Status == (int)RezervacijaStatus.Spremna)
            {
                return BadRequest("Aktivna rezervacija ne može biti obrisana. Otkažite rezervaciju pre brisanja.");
            }

            try
            {
                Context.Rezervacije.Remove(rezervacija);
                await Context.SaveChangesAsync();
                return Ok("Rezervacija je uspešno izbrisana.");
            }
            catch (Exception e)
            {
                return BadRequest($"Greška prilikom brisanja rezervacije: {e.Message}");
            }
        }

        private IQueryable<Rezervacija> RezervacijeSaDetaljima()
        {
            return Context.Rezervacije
                .Include(r => r.Knjiga)
                    .ThenInclude(k => k!.Autor)
                .Include(r => r.Clan)
                .Include(r => r.Primerak);
        }

        private async Task<List<RezervacijaDTO>> PripremiZaPrikazAsync(List<Rezervacija> rezervacije)
        {
            var pozicije = await IzracunajPozicijeAsync();

            return rezervacije.Select(r => new RezervacijaDTO
            {
                Id = r.Id,
                DatumRezervacije = r.DatumRezervacije,
                Status = ((RezervacijaStatus)r.Status).ToString(),
                RokZaPreuzimanje = r.RokZaPreuzimanje,
                DatumRealizacije = r.DatumRealizacije,
                DatumOtkazivanja = r.DatumOtkazivanja,
                PozicijaNaListi = pozicije.TryGetValue(r.Id, out var pozicija) ? pozicija : null,
                Knjiga = r.Knjiga == null ? null : new KnjigaRezervacijeDTO
                {
                    ID = r.Knjiga.ID,
                    Naziv = r.Knjiga.Naziv,
                    ISBN = r.Knjiga.ISBN,
                    Autor = r.Knjiga.Autor?.ImePrezime
                },
                Clan = r.Clan == null ? null : new ClanRezervacijeDTO
                {
                    BrojClanskeKarte = r.Clan.BrojClanskeKarte,
                    ImePrezime = r.Clan.ImePrezime,
                    Telefon = r.Clan.Telefon
                },
                Primerak = r.Primerak == null ? null : new PrimerakRezervacijeDTO
                {
                    ID = r.Primerak.ID,
                    InventarskiBroj = r.Primerak.InventarskiBroj
                }
            }).ToList();
        }

        private async Task<Dictionary<int, int>> IzracunajPozicijeAsync()
        {
            var aktivne = await Context.Rezervacije
                .Where(r => r.Status == (int)RezervacijaStatus.Aktivna ||
                            r.Status == (int)RezervacijaStatus.Spremna)
                .OrderBy(r => r.DatumRezervacije)
                .ThenBy(r => r.Id)
                .Select(r => new { r.Id, KnjigaID = r.Knjiga!.ID })
                .ToListAsync();

            var pozicije = new Dictionary<int, int>();

            foreach (var grupa in aktivne.GroupBy(r => r.KnjigaID))
            {
                int pozicija = 1;
                foreach (var rezervacija in grupa)
                {
                    pozicije[rezervacija.Id] = pozicija++;
                }
            }

            return pozicije;
        }

        private async Task<int> IzracunajPozicijuAsync(Rezervacija rezervacija)
        {
            var pozicije = await IzracunajPozicijeAsync();
            return pozicije.TryGetValue(rezervacija.Id, out var pozicija) ? pozicija : 1;
        }

        private async Task OslobodiIstekleRezervacijeAsync()
        {
            var sada = DateTime.Now;

            var istekle = await Context.Rezervacije
                .Include(r => r.Knjiga)
                .Include(r => r.Primerak)
                .Where(r => r.Status == (int)RezervacijaStatus.Spremna &&
                            r.RokZaPreuzimanje.HasValue &&
                            r.RokZaPreuzimanje.Value < sada)
                .OrderBy(r => r.DatumRezervacije)
                .ThenBy(r => r.Id)
                .ToListAsync();

            if (istekle.Count == 0)
                return;

            foreach (var rezervacija in istekle)
            {
                var primerak = rezervacija.Primerak;
                var knjigaId = rezervacija.Knjiga!.ID;

                rezervacija.Status = (int)RezervacijaStatus.Istekla;
                rezervacija.Primerak = null;

                if (primerak != null)
                {
                    primerak.Status = (int)StatusPrimerka.Dostupno;
                    await DodeliSledecuRezervacijuAsync(knjigaId, primerak);
                }

                // Sačuvaj posle svake istekle rezervacije kako bi naredna
                // dodela primerka videla ažurirane statuse u bazi.
                await Context.SaveChangesAsync();
            }
        }

        private async Task<Rezervacija?> DodeliSledecuRezervacijuAsync(int knjigaId, Primerak primerak)
        {
            return await RezervacijaUtils.DodeliSledecuRezervacijuAsync(Context, knjigaId, primerak);
        }

        private static bool JeValidanIsbn(string? isbn)
        {
            return !string.IsNullOrWhiteSpace(isbn) &&
                   (isbn.Length == 10 || isbn.Length == 13) &&
                   isbn.All(char.IsDigit);
        }
    }
}
