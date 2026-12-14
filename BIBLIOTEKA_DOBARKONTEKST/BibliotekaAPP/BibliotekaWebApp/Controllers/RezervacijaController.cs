using System.Data;
using BibliotekaWebApp.Utils;
using DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Models;

namespace BibliotekaWebApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RezervacijaController : ControllerBase
    {
        public BibliotekaContext Context { get; set; }

        public RezervacijaController(BibliotekaContext context)
        {
            Context = context;
        }

        [HttpPost("KreirajRezervaciju/{isbn}")]
        public async Task<ActionResult> KreirajRezervaciju(
            string isbn,
            [FromBody] KreiranjeRezervacijeDTO dto)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return BadRequest(new { poruka = "ISBN nije ispravan." });

            if (dto == null)
                return BadRequest(new { poruka = "Podaci o rezervaciji nisu poslati." });

            if (!dto.BrojClanskeKarte.HasValue
                || dto.BrojClanskeKarte < 100
                || dto.BrojClanskeKarte > 100000)
            {
                return BadRequest(new { poruka = "Broj članske karte nije validan." });
            }

            var telefon = dto.Telefon?.Trim();

            if (string.IsNullOrWhiteSpace(telefon)
                || telefon.Length < 9
                || telefon.Length > 10
                || !telefon.All(char.IsDigit))
            {
                return BadRequest(new { poruka = "Broj telefona nije validan." });
            }

            try
            {
                await RezervacijaProcessor.ObradiAsync(Context, DateTime.Now);

                var knjiga = await Context.Knjige
                    .FirstOrDefaultAsync(k => k.ISBN == isbn);

                if (knjiga == null)
                    return NotFound(new { poruka = $"Knjiga sa ISBN-om '{isbn}' ne postoji." });

                var clan = await Context.Clanovi
                    .FirstOrDefaultAsync(c => c.BrojClanskeKarte == dto.BrojClanskeKarte);

                if (clan == null)
                    return BadRequest(new { poruka = "Član sa datim brojem članske karte ne postoji." });

                if (!string.Equals(clan.Telefon?.Trim(), telefon, StringComparison.Ordinal))
                    return BadRequest(new { poruka = "Broj telefona se ne poklapa sa podacima člana." });

                if (clan.ClanarinaVaziDo.Date < DateTime.Today)
                    return BadRequest(new { poruka = "Članarina je istekla." });

                var imaPrekoracenje = await Context.Iznajmljivanja
                    .AnyAsync(i => i.Clan != null
                                   && i.Clan.Id == clan.Id
                                   && i.DatumVracanja == null
                                   && i.RokZaVracanje < DateTime.Now);

                if (imaPrekoracenje)
                {
                    return BadRequest(new
                    {
                        poruka = "Član ima nevraćena iznajmljivanja sa prekoračenim rokom."
                    });
                }

                var imaAktivnuRezervaciju = await Context.Rezervacije
                    .AnyAsync(r => r.ClanID == clan.Id
                                   && r.KnjigaID == knjiga.ID
                                   && (r.Status == StatusRezervacije.NaCekanju
                                       || r.Status == StatusRezervacije.SpremnaZaPreuzimanje));

                if (imaAktivnuRezervaciju)
                {
                    return BadRequest(new
                    {
                        poruka = "Član već ima aktivnu rezervaciju za ovu knjigu."
                    });
                }

                var imaDostupnihPrimeraka = await Context.Primerci
                    .AnyAsync(p => p.Knjiga != null
                                   && p.Knjiga.ID == knjiga.ID
                                   && p.Status == (int)StatusPrimerka.Dostupno);

                if (imaDostupnihPrimeraka)
                {
                    return BadRequest(new
                    {
                        poruka = "Knjiga trenutno ima dostupnih primeraka, pa rezervacija nije potrebna."
                    });
                }

                var rezervacija = new Rezervacija
                {
                    KnjigaID = knjiga.ID,
                    Knjiga = knjiga,
                    ClanID = clan.Id,
                    Clan = clan,
                    DatumRezervacije = DateTime.Now,
                    Status = StatusRezervacije.NaCekanju
                };

                Context.Rezervacije.Add(rezervacija);
                await Context.SaveChangesAsync();

                // Primerak je mogao postati dostupan između provere i čuvanja rezervacije.
                await RezervacijaProcessor.ObradiAsync(Context, DateTime.Now);

                var detalji = await UcitajDetaljeAsync(rezervacija.Id);

                return StatusCode(StatusCodes.Status201Created, detalji);
            }
            catch (DbUpdateConcurrencyException)
            {
                return BadRequest(new
                {
                    poruka = "Podaci su u međuvremenu izmenjeni. Pokušajte ponovo."
                });
            }
            catch (DbUpdateException)
            {
                return BadRequest(new
                {
                    poruka = "Rezervacija nije moguća zbog istovremene izmene podataka. Pokušajte ponovo."
                });
            }
            catch (Exception e)
            {
                return BadRequest(new
                {
                    poruka = $"Greška prilikom kreiranja rezervacije: {e.Message}"
                });
            }
        }

        [HttpGet("PreuzmiSveRezervacije")]
        public async Task<ActionResult> PreuzmiSveRezervacije()
        {
            try
            {
                await RezervacijaProcessor.ObradiAsync(Context, DateTime.Now);

                var rezervacije = await UcitajOsnovniUpit()
                    .AsNoTracking()
                    .OrderBy(r => r.DatumRezervacije)
                    .ThenBy(r => r.Id)
                    .ToListAsync();

                return Ok(rezervacije.Select(Mapiraj).ToList());
            }
            catch (Exception e)
            {
                return BadRequest(new { poruka = e.Message });
            }
        }

        [HttpGet("PreuzmiRezervaciju/{id}")]
        public async Task<ActionResult> PreuzmiRezervaciju(int id)
        {
            if (id <= 0)
                return BadRequest(new { poruka = "Id rezervacije nije validan." });

            try
            {
                await RezervacijaProcessor.ObradiAsync(Context, DateTime.Now);

                var rezervacija = await UcitajDetaljeAsync(id);

                if (rezervacija == null)
                    return NotFound(new { poruka = "Rezervacija ne postoji." });

                return Ok(rezervacija);
            }
            catch (Exception e)
            {
                return BadRequest(new { poruka = e.Message });
            }
        }

        [HttpPost("RealizujRezervaciju/{id}")]
        public async Task<ActionResult> RealizujRezervaciju(int id)
        {
            if (id <= 0)
                return BadRequest(new { poruka = "Id rezervacije nije validan." });

            IDbContextTransaction? transakcija = null;

            try
            {
                await RezervacijaProcessor.ObradiAsync(Context, DateTime.Now);

                if (Context.Database.IsRelational())
                {
                    transakcija = await Context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                }

                var rezervacija = await Context.Rezervacije
                    .Include(r => r.Clan)
                    .Include(r => r.Knjiga)
                    .Include(r => r.Primerak)
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (rezervacija == null)
                    return NotFound(new { poruka = "Rezervacija ne postoji." });

                if (rezervacija.Status == StatusRezervacije.Realizovana)
                    return BadRequest(new { poruka = "Rezervacija je već realizovana." });

                if (rezervacija.Status == StatusRezervacije.Istekla)
                    return BadRequest(new { poruka = "Rezervacija je istekla." });

                if (rezervacija.Status != StatusRezervacije.SpremnaZaPreuzimanje)
                {
                    return BadRequest(new
                    {
                        poruka = "Rezervacija još uvek nije spremna za preuzimanje."
                    });
                }

                var now = DateTime.Now;

                if (!rezervacija.RokZaPreuzimanje.HasValue
                    || rezervacija.RokZaPreuzimanje.Value <= now)
                {
                    // Zaštita u slučaju da obrada nije stigla da obeleži rezervaciju kao isteklu.
                    rezervacija.Status = StatusRezervacije.Istekla;
                    rezervacija.DatumIsteka = now;

                    if (rezervacija.Primerak != null
                        && rezervacija.Primerak.Status == (int)StatusPrimerka.Rezervisano)
                    {
                        rezervacija.Primerak.Status = (int)StatusPrimerka.Dostupno;
                    }

                    await Context.SaveChangesAsync();
                    await RezervacijaProcessor.ObradiAsync(Context, now);

                    if (transakcija != null)
                    {
                        await transakcija.CommitAsync();
                        await transakcija.DisposeAsync();
                        transakcija = null;
                    }

                    return BadRequest(new { poruka = "Rok za preuzimanje rezervacije je istekao." });
                }

                if (rezervacija.Primerak == null)
                    return BadRequest(new { poruka = "Rezervacija nema dodeljen primerak." });

                if (rezervacija.Primerak.Status != (int)StatusPrimerka.Rezervisano)
                {
                    return BadRequest(new
                    {
                        poruka = "Dodeljeni primerak više nije rezervisan za ovu rezervaciju."
                    });
                }

                var clan = rezervacija.Clan!;

                if (clan.ClanarinaVaziDo.Date < now.Date)
                {
                    return BadRequest(new
                    {
                        poruka = "Članarina člana je istekla, pa realizacija rezervacije nije moguća."
                    });
                }

                var imaPrekoracenje = await Context.Iznajmljivanja
                    .AnyAsync(i => i.Clan != null
                                   && i.Clan.Id == clan.Id
                                   && i.DatumVracanja == null
                                   && i.RokZaVracanje < now);

                if (imaPrekoracenje)
                {
                    return BadRequest(new
                    {
                        poruka = "Član ima nevraćena iznajmljivanja sa prekoračenim rokom."
                    });
                }

                var imaDruguSpremnuRezervaciju = await Context.Rezervacije
                    .AnyAsync(r => r.Id != rezervacija.Id
                                   && r.ClanID == clan.Id
                                   && r.KnjigaID == rezervacija.KnjigaID
                                   && r.Status == StatusRezervacije.SpremnaZaPreuzimanje);

                if (imaDruguSpremnuRezervaciju)
                {
                    return BadRequest(new
                    {
                        poruka = "Član već ima rezervisan primerak za ovu knjigu."
                    });
                }

                var iznajmljivanje = new Iznajmljivanje
                {
                    DatumIznajmljivanja = now,
                    DatumVracanja = null,
                    RokZaVracanje = now.AddDays(14),
                    Primerak = rezervacija.Primerak,
                    Clan = clan
                };

                Context.Iznajmljivanja.Add(iznajmljivanje);

                rezervacija.Iznajmljivanje = iznajmljivanje;
                rezervacija.Status = StatusRezervacije.Realizovana;
                rezervacija.DatumRealizacije = now;
                rezervacija.Primerak.Status = (int)StatusPrimerka.Iznajmljeno;

                await Context.SaveChangesAsync();

                if (transakcija != null)
                    await transakcija.CommitAsync();

                return Ok(new RealizovanaRezervacijaDTO
                {
                    Id = rezervacija.Id,
                    Status = rezervacija.Status.ToString(),
                    BrojClanskeKarte = clan.BrojClanskeKarte,
                    KnjigaIsbn = rezervacija.Knjiga?.ISBN,
                    PrimerakInventarskiBroj = rezervacija.Primerak.InventarskiBroj,
                    DatumRealizacije = now,
                    IznajmljivanjeId = iznajmljivanje.Id
                });
            }
            catch (DbUpdateConcurrencyException)
            {
                return BadRequest(new
                {
                    poruka = "Rezervacija je u međuvremenu izmenjena. Pokušajte ponovo."
                });
            }
            catch (Exception e)
            {
                return BadRequest(new
                {
                    poruka = $"Greška prilikom realizacije rezervacije: {e.Message}"
                });
            }
            finally
            {
                if (transakcija != null)
                    await transakcija.DisposeAsync();
            }
        }

        private IQueryable<Rezervacija> UcitajOsnovniUpit()
        {
            return Context.Rezervacije
                .Include(r => r.Clan)
                .Include(r => r.Knjiga)
                .Include(r => r.Primerak);
        }

        private async Task<RezervacijaDTO?> UcitajDetaljeAsync(int id)
        {
            var rezervacija = await UcitajOsnovniUpit()
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);

            return rezervacija == null ? null : Mapiraj(rezervacija);
        }

        private static RezervacijaDTO Mapiraj(Rezervacija r)
        {
            return new RezervacijaDTO
            {
                Id = r.Id,
                BrojClanskeKarte = r.Clan?.BrojClanskeKarte ?? 0,
                ImePrezimeClana = r.Clan?.ImePrezime,
                Telefon = r.Clan?.Telefon,
                KnjigaIsbn = r.Knjiga?.ISBN,
                NazivKnjige = r.Knjiga?.Naziv,
                DatumRezervacije = r.DatumRezervacije,
                Status = r.Status.ToString(),
                PrimerakInventarskiBroj = r.Primerak?.InventarskiBroj,
                DatumSpremnosti = r.DatumSpremnosti,
                RokZaPreuzimanje = r.RokZaPreuzimanje,
                DatumRealizacije = r.DatumRealizacije,
                DatumIsteka = r.DatumIsteka,
                IznajmljivanjeId = r.IznajmljivanjeID
            };
        }
    }
}
