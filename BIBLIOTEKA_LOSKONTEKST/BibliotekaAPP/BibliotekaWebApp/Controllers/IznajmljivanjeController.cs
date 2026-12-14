using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using BibliotekaWebApp.Utils;

namespace BibliotekaWebApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class IznajmljivanjeController : ControllerBase
    {
        public BibliotekaContext Context { get; set; }

        public IznajmljivanjeController (BibliotekaContext context)
        {
            Context = context;
        }

        [HttpGet]
        [Route("PreuzmiSvaIznajmljivanja")]
        public async Task<ActionResult> PreuzmiSvaIznajmljivanja()
        {
            try
            {
                var iznajmljivanja = await Context.Iznajmljivanja
                    .Include(i => i.Primerak)
                        .ThenInclude(p => p!.Knjiga)
                    .Include(i => i.Clan)
                    .OrderByDescending(i => i.DatumIznajmljivanja)
                    .ThenBy(i=>i.Clan!.BrojClanskeKarte)
                    .Select(i => new
                    {
                        i.Id,
                        i.DatumIznajmljivanja,
                        i.DatumVracanja,
                        i.RokZaVracanje,

                        Primerak = new
                        {
                            i.Primerak!.InventarskiBroj,
                            KnjigaNaziv = i.Primerak.Knjiga!.Naziv
                        },

                        Clan = new
                        {
                            i.Clan!.BrojClanskeKarte,
                            i.Clan.ImePrezime
                        }
                    })
                    .ToListAsync();

                return Ok(iznajmljivanja);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("PreuzmiIznajmljivanjaClana/{brojClanskeKarte}")]
        public async Task<ActionResult> PreuzmiIznajmljivanjaClana(int brojClanskeKarte)
        {
            if (brojClanskeKarte == 0)
                return BadRequest("Broj članske karte nije validan.");

            try
            {
                var clan = await Context.Clanovi
                    .FirstOrDefaultAsync(c => c.BrojClanskeKarte == brojClanskeKarte);

                if (clan == null)
                    return NotFound($"Član sa brojem članske karte '{brojClanskeKarte}' ne postoji.");

                var iznajmljivanja = await Context.Iznajmljivanja
                    .Include(i => i.Primerak)
                        .ThenInclude(p => p!.Knjiga)
                    .Where(i => i.Clan!.Id == clan.Id)
                    .OrderByDescending(i => i.DatumIznajmljivanja)
                    .Select(i => new
                    {
                        i.Id,
                        i.DatumIznajmljivanja,
                        i.DatumVracanja,
                        i.RokZaVracanje,

                        Primerak = new
                        {
                            i.Primerak!.InventarskiBroj,
                            KnjigaNaziv = i.Primerak.Knjiga!.Naziv
                        },

                        Clan = new
                        {
                            i.Clan!.BrojClanskeKarte,
                            i.Clan.ImePrezime
                        }
                    })
                    .ToListAsync();

                if (iznajmljivanja.Count == 0)
                    return Ok("Član trenutno nema iznajmljivanja.");

                return Ok(iznajmljivanja);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [HttpGet]
        [Route("PreuzmiIznajmljivanjaPrimerka/{inventarskiBroj}")]
        public async Task<ActionResult> PreuzmiIznajmljivanjaPrimerka(string inventarskiBroj)
        {
            if (string.IsNullOrWhiteSpace(inventarskiBroj))
                return BadRequest("Inventarski broj nije validan.");

            try
            {

                var primerak = await Context.Primerci
                    .Include(p => p.Knjiga)
                    .FirstOrDefaultAsync(p => p.InventarskiBroj == inventarskiBroj);

                if (primerak == null)
                    return NotFound($"Primerak sa inventarskim brojem '{inventarskiBroj}' ne postoji.");

                var iznajmljivanja = await Context.Iznajmljivanja
                    .Include(i => i.Clan)
                    .Where(i => i.Primerak!.ID == primerak.ID)
                    .OrderByDescending(i => i.DatumIznajmljivanja)
                    .Select(i => new
                    {
                        i.Id,
                        i.DatumIznajmljivanja,
                        i.DatumVracanja,
                        i.RokZaVracanje,

                        Primerak = new
                        {
                            i.Primerak!.InventarskiBroj,
                            KnjigaNaziv = i.Primerak.Knjiga!.Naziv
                        },

                        Clan = new
                        {
                            i.Clan!.BrojClanskeKarte,
                            i.Clan.ImePrezime

                        }
                    })
                    .ToListAsync();

                if (iznajmljivanja.Count == 0)
                    return Ok("Za dati primerak trenutno nema iznajmljivanja.");

                return Ok(iznajmljivanja);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("PreuzmiNevracenaIznajmljivanjaPrimerka/{inventarskiBroj}")]
        public async Task<ActionResult> PreuzmiNevracenaIznajmljivanjaPrimerka(string inventarskiBroj)
        {
            if (string.IsNullOrWhiteSpace(inventarskiBroj))
                return BadRequest("Inventarski broj nije validan.");

            try
            {
                var primerak = await Context.Primerci
                    .Include(p => p.Knjiga)
                    .FirstOrDefaultAsync(p => p.InventarskiBroj == inventarskiBroj);

                if (primerak == null)
                    return NotFound($"Primerak sa inventarskim brojem '{inventarskiBroj}' ne postoji.");

                var iznajmljivanja = await Context.Iznajmljivanja
                    .Include(i => i.Clan)
                    .Where(i => i.Primerak!.ID == primerak.ID && i.DatumVracanja == null)
                    .OrderByDescending(i => i.DatumIznajmljivanja)
                    .Select(i => new
                    {
                        i.Id,
                        i.DatumIznajmljivanja,
                        i.DatumVracanja,
                        i.RokZaVracanje,

                        Primerak = new
                        {
                            i.Primerak!.InventarskiBroj,
                            KnjigaNaziv = i.Primerak.Knjiga!.Naziv
                        },

                        Clan = new
                        {
                            i.Clan!.BrojClanskeKarte,
                            i.Clan.ImePrezime
                        }
                    })
                    .ToListAsync();

                if (iznajmljivanja.Count == 0)
                    return Ok("Za dati primerak trenutno nema nevraćenih iznajmljivanja.");

                return Ok(iznajmljivanja);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("PreuzmiPrekoracenaIznajmljivanjaPrimerka/{inventarskiBroj}")]
        public async Task<ActionResult> PreuzmiPrekoracenaIznajmljivanjaPrimerka(string inventarskiBroj)
        {
            if (string.IsNullOrWhiteSpace(inventarskiBroj))
                return BadRequest("Inventarski broj nije validan.");

            try
            {
                var primerak = await Context.Primerci
                    .Include(p => p.Knjiga)
                    .FirstOrDefaultAsync(p => p.InventarskiBroj == inventarskiBroj);

                if (primerak == null)
                    return NotFound($"Primerak sa inventarskim brojem '{inventarskiBroj}' ne postoji.");

                var iznajmljivanja = await Context.Iznajmljivanja
                    .Include(i => i.Clan)
                    .Where(i =>
                        i.Primerak!.ID == primerak.ID &&
                        i.DatumVracanja == null &&
                        i.RokZaVracanje < DateTime.Now
                    )
                    .OrderBy(i => i.DatumIznajmljivanja)
                    .Select(i => new
                    {
                        i.Id,
                        i.DatumIznajmljivanja,
                        i.DatumVracanja,
                        i.RokZaVracanje,

                        Primerak = new
                        {
                            i.Primerak!.InventarskiBroj,
                            KnjigaNaziv = i.Primerak.Knjiga!.Naziv
                        },

                        Clan = new
                        {
                            i.Clan!.BrojClanskeKarte,
                            i.Clan.ImePrezime
                        }
                    })
                    .ToListAsync();

                if (iznajmljivanja.Count == 0)
                    return Ok("Za dati primerak trenutno nema prekoračenih iznajmljivanja.");

                return Ok(iznajmljivanja);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }



        [HttpGet]
        [Route("PreuzmiNevracenaIznajmljivanjaClana/{brojClanskeKarte}")]
        public async Task<ActionResult> PreuzmiNevracenaIznajmljivanjaClana(int brojClanskeKarte)
        {
            if (brojClanskeKarte == 0)
                return BadRequest("Broj članske karte nije validan.");

            try
            {

                var clan = await Context.Clanovi
                    .FirstOrDefaultAsync(c => c.BrojClanskeKarte == brojClanskeKarte);

                if (clan == null)
                    return NotFound($"Član sa brojem članske karte '{brojClanskeKarte}' ne postoji.");

                var iznajmljivanja = await Context.Iznajmljivanja
                    .Include(i => i.Primerak)
                        .ThenInclude(p => p!.Knjiga)
                    .Where(i => i.Clan!.Id == clan.Id && i.DatumVracanja == null)
                    .OrderByDescending(i => i.DatumIznajmljivanja)
                    .Select(i => new
                    {
                        i.Id,
                        i.DatumIznajmljivanja,
                        i.DatumVracanja,
                        i.RokZaVracanje,

                        Primerak = new
                        {
                            i.Primerak!.InventarskiBroj,
                            KnjigaNaziv = i.Primerak.Knjiga!.Naziv
                        },

                        Clan = new
                        {
                            i.Clan!.BrojClanskeKarte,
                            i.Clan.ImePrezime
                        }
                    })
                    .ToListAsync();

                if (iznajmljivanja.Count == 0)
                    return Ok("Član trenutno nema nevraćena iznajmljivanja.");

                return Ok(iznajmljivanja);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("PreuzmiPrekoracenaIznajmljivanjaClana/{brojClanskeKarte}")]
        public async Task<ActionResult> PreuzmiPrekoracenaIznajmljivanjaClana(int brojClanskeKarte)
        {
            if (brojClanskeKarte == 0)
                return BadRequest("Broj članske karte nije validan.");

            try
            {
                var clan = await Context.Clanovi
                    .FirstOrDefaultAsync(c => c.BrojClanskeKarte == brojClanskeKarte);

                if (clan == null)
                    return NotFound($"Član sa brojem članske karte '{brojClanskeKarte}' ne postoji.");

                var prekoracenaIznajmljivanja = await Context.Iznajmljivanja
                    .Include(i => i.Primerak)
                        .ThenInclude(p => p!.Knjiga)
                    .Where(i => i.Clan!.Id == clan.Id 
                                && i.DatumVracanja == null 
                                && i.RokZaVracanje < DateTime.Now)
                    .OrderBy(i => i.DatumIznajmljivanja)
                    .Select(i => new
                    {
                        i.Id,
                        i.DatumIznajmljivanja,
                        i.DatumVracanja,
                        i.RokZaVracanje,

                        Primerak = new
                        {
                            i.Primerak!.InventarskiBroj,
                            KnjigaNaziv = i.Primerak.Knjiga!.Naziv
                        },

                        Clan = new
                        {
                            i.Clan!.BrojClanskeKarte,
                            i.Clan.ImePrezime
                        }
                    })
                    .ToListAsync();

                if (prekoracenaIznajmljivanja.Count == 0)
                    return Ok(new List<object>());

                return Ok(prekoracenaIznajmljivanja);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("PreuzmiSvaNevracenaIznajmljivanja")]
        public async Task<ActionResult> PreuzmiSvaNevracenaIznajmljivanja()
        {
            try
            {
                var iznajmljivanja = await Context.Iznajmljivanja
                    .Include(i => i.Primerak)
                        .ThenInclude(p => p!.Knjiga)
                    .Include(i => i.Clan)
                    .Where(i => i.DatumVracanja == null)
                    .OrderByDescending(i => i.DatumIznajmljivanja)
                    .Select(i => new
                    {
                        i.Id,
                        i.DatumIznajmljivanja,
                        i.DatumVracanja,
                        i.RokZaVracanje,

                        Primerak = new
                        {
                            i.Primerak!.InventarskiBroj,
                            KnjigaNaziv = i.Primerak.Knjiga!.Naziv
                        },

                        Clan = new
                        {
                            i.Clan!.BrojClanskeKarte,
                            i.Clan.ImePrezime
                        }
                    })
                    .ToListAsync();

                if (iznajmljivanja.Count == 0)
                    return Ok("Trenutno nema nevraćenih iznajmljivanja.");

                return Ok(iznajmljivanja);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("PreuzmiSvaPrekoracenaIznajmljivanja")]
        public async Task<ActionResult> PreuzmiSvaPrekoracenaIznajmljivanja()
        {
            try
            {
                var prekoracenaIznajmljivanja = await Context.Iznajmljivanja
                    .Include(i => i.Primerak)
                        .ThenInclude(p => p!.Knjiga)
                    .Include(i => i.Clan)
                    .Where(i => i.DatumVracanja == null && i.RokZaVracanje < DateTime.Now)
                    .OrderBy(i => i.DatumIznajmljivanja)
                    .Select(i => new
                    {
                        i.Id,
                        i.DatumIznajmljivanja,
                        i.DatumVracanja,
                        i.RokZaVracanje,

                        Primerak = new
                        {
                            i.Primerak!.InventarskiBroj,
                            KnjigaNaziv = i.Primerak.Knjiga!.Naziv
                        },

                        Clan = new
                        {
                            i.Clan!.BrojClanskeKarte,
                            i.Clan.ImePrezime
                        }
                    })
                    .ToListAsync();

                if (prekoracenaIznajmljivanja.Count == 0)
                    return Ok("Trenutno nema prekoračenih iznajmljivanja.");

                return Ok(prekoracenaIznajmljivanja);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("ProveriClana/{brojClanskeKarte}")]
        public async Task<ActionResult> ProveriClana(int brojClanskeKarte)
        {
            if (brojClanskeKarte == 0)
                return BadRequest("Broj članske karte nije validan.");

            try
            {
                var clan = await Context.Clanovi
                    .FirstOrDefaultAsync(c => c.BrojClanskeKarte == brojClanskeKarte);

                if (clan == null)
                    return NotFound($"Član sa brojem članske karte '{brojClanskeKarte}' ne postoji.");

                var prekoracenaIznajmljivanja = await Context.Iznajmljivanja
                    .Include(i => i.Primerak)
                        .ThenInclude(p => p!.Knjiga)
                    .Where(i => i.Clan!.Id == clan.Id 
                                && i.DatumVracanja == null 
                                && i.RokZaVracanje < DateTime.Now)
                    .OrderBy(i => i.DatumIznajmljivanja)
                    .Select(i => new
                    {
                        i.Id,
                        i.DatumIznajmljivanja,
                        i.DatumVracanja,
                        i.RokZaVracanje,

                        Primerak = new
                        {
                            i.Primerak!.InventarskiBroj,
                            KnjigaNaziv = i.Primerak.Knjiga!.Naziv
                        },

                        Clan = new
                        {
                            i.Clan!.BrojClanskeKarte,
                            i.Clan.ImePrezime
                        }
                    })
                    .ToListAsync();

                if(clan.ClanarinaVaziDo < DateTime.Today && prekoracenaIznajmljivanja.Count == 0)
                    return BadRequest("Članarina je istekla!");

                if(clan.ClanarinaVaziDo < DateTime.Today && prekoracenaIznajmljivanja.Count != 0)
                    return BadRequest("Članarina je istekla i član ima prekoračena iznajmljivanja!");    

                if (prekoracenaIznajmljivanja.Count == 0)
                    return Ok(new List<object>());

                return Ok(prekoracenaIznajmljivanja);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("DodajIznajmljivanje")]
        public async Task<ActionResult> DodajIznajmljivanje([FromBody] DodavanjeIznajmljivanjaDTO dto)
        {
            if (dto == null)
                return BadRequest("Podaci o iznajmljivanju nisu poslati.");

            
            if (!string.IsNullOrWhiteSpace(dto.PrimerakInventarskiBroj) )
            {
                if(dto.PrimerakInventarskiBroj.Length > 30)
                {
                    return BadRequest("Nevalidan inventarski broj primerka!");
                }
            }
            else
            {
                return BadRequest("Unesite inventarski broj primerka!");
            }

            if (dto.ClanBrojClanskeKarte != null)
            {
                if (dto.ClanBrojClanskeKarte < 100 || dto.ClanBrojClanskeKarte > 100000)
                    return BadRequest("Nevalidan broj članske karte!");
            }
            else
            {
                return BadRequest("Unesite broj članske karte!");
            }
            
            var primerak = await Context.Primerci
                .Include(p => p.Iznajmljivanja)
                .Include(p => p.Knjiga)
                .FirstOrDefaultAsync(p => p.InventarskiBroj == dto.PrimerakInventarskiBroj);

            if (primerak == null)
                return NotFound($"Primerak sa inventarskim brojem '{dto.PrimerakInventarskiBroj}' ne postoji!");

            if (primerak.Status != (int)StatusPrimerka.Dostupno)
            {
                string statusPoruka;
                if (primerak.Status == (int)StatusPrimerka.Iznajmljeno)
                    statusPoruka = "Ovaj primerak je trenutno iznajmljen.";
                else if (primerak.Status == (int)StatusPrimerka.Rezervisano)
                    statusPoruka = "Ovaj primerak je rezervisan i trenutno nije dostupan.";
                else
                    statusPoruka = "Ovaj primerak je u restauraciji i trenutno nije dostupan.";

                return BadRequest(statusPoruka);
            }

            var clan = await Context.Clanovi
                .FirstOrDefaultAsync(c => c.BrojClanskeKarte == dto.ClanBrojClanskeKarte);

            if (clan == null)
                return NotFound($"Član sa brojem članske karte '{dto.ClanBrojClanskeKarte}' ne postoji!");

            if(clan.ClanarinaVaziDo < DateTime.Today)
                return BadRequest("Članarina je istekla!");

            bool imaPrekoracenih = await Context.Iznajmljivanja
                .AnyAsync(i => i.Clan!.Id == clan.Id &&
                            i.DatumVracanja == null &&
                            i.RokZaVracanje < DateTime.Now);

            if (imaPrekoracenih)
                return BadRequest("Član ima nevraćena iznajmljivanja sa prekoračenim rokom. Nije moguće iznajmiti novu knjigu.");

            bool vecIznajmljen = await Context.Iznajmljivanja
                .AnyAsync(i => i.Primerak!.ID == primerak.ID && i.DatumVracanja == null);

            if (vecIznajmljen)
                return BadRequest("Ovaj primerak je trenutno iznajmljen i ne može se ponovo iznajmiti dok se ne vrati.");

            var novoIznajmljivanje = new Iznajmljivanje
            {
                Primerak = primerak,
                Clan = clan,
                DatumIznajmljivanja = DateTime.Now,
                DatumVracanja = null,
                RokZaVracanje = DateTime.Now.AddDays(14)
            };

            try
            {
                Context.Iznajmljivanja.Add(novoIznajmljivanje);

                primerak.Status = (int)StatusPrimerka.Iznajmljeno;

                await Context.SaveChangesAsync();
                return Ok("Iznajmljivanje je uspešno dodato!");
            }
            catch (Exception e)
            {
                return BadRequest($"Greška prilikom dodavanja iznajmljivanja: {e.Message}");
            }
        }

        [HttpPut]
        [Route("ProduziRokZaVracanje")]
        public async Task<ActionResult> ProduziRokZaVracanje(
            [FromQuery] string primerakInventarskiBroj,
            [FromQuery] int clanBrojClanskeKarte,
            [FromQuery] string datumIznajmljivanja)
        {
            if (string.IsNullOrWhiteSpace(primerakInventarskiBroj) || primerakInventarskiBroj.Length > 30)
                return BadRequest("Inventarski broj primerka nije validan.");

            if (clanBrojClanskeKarte < 100 || clanBrojClanskeKarte > 100000)
                return BadRequest("Broj članske karte nije validan.");

            if (!DateTime.TryParseExact(
                datumIznajmljivanja,
                "dd.MM.yyyy. HH:mm",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime datum))
            {
                return BadRequest("Datum iznajmljivanja nije u validnom formatu (dd.MM.yyyy. HH:mm).");
            }

            var iznajmljivanje = await Context.Iznajmljivanja
                .Include(i => i.Primerak)
                .Include(i => i.Clan)
                .FirstOrDefaultAsync(i =>
                    i.Primerak!.InventarskiBroj == primerakInventarskiBroj &&
                    i.Clan!.BrojClanskeKarte == clanBrojClanskeKarte &&
                    i.DatumIznajmljivanja.Year == datum.Year &&
                    i.DatumIznajmljivanja.Month == datum.Month &&
                    i.DatumIznajmljivanja.Day == datum.Day &&
                    i.DatumIznajmljivanja.Hour == datum.Hour &&
                    i.DatumIznajmljivanja.Minute == datum.Minute);

            if (iznajmljivanje == null)
                return NotFound("Iznajmljivanje nije pronađeno.");

            if (iznajmljivanje.DatumVracanja != null)
                return BadRequest("Rok nije moguće produžiti jer je knjiga već vraćena.");

            iznajmljivanje.RokZaVracanje = iznajmljivanje.RokZaVracanje.AddDays(14);

            try
            {
                await Context.SaveChangesAsync();
                return Ok(new {
                    rokZaVracanje = iznajmljivanje.RokZaVracanje,
                    datumVracanja = iznajmljivanje.DatumVracanja
                });

            }
            catch (Exception e)
            {
                return BadRequest($"Greška prilikom produženja roka: {e.Message}");
            }
        }

        [HttpPut]
        [Route("VratiIznajmljivanje")]
        public async Task<ActionResult> VratiIznajmljivanje(
            [FromQuery] string primerakInventarskiBroj,
            [FromQuery] int clanBrojClanskeKarte,
            [FromQuery] string datumIznajmljivanja)
        {
            if (string.IsNullOrWhiteSpace(primerakInventarskiBroj) || primerakInventarskiBroj.Length > 30)
                return BadRequest("Inventarski broj primerka nije validan.");

            if (clanBrojClanskeKarte < 100 || clanBrojClanskeKarte > 100000)
                return BadRequest("Broj članske karte nije validan.");

            if (!DateTime.TryParseExact(
                datumIznajmljivanja,
                "dd.MM.yyyy. HH:mm",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime datum))
            {
                return BadRequest("Datum iznajmljivanja nije u validnom formatu (dd.MM.yyyy. HH:mm).");
            }

            var iznajmljivanje = await Context.Iznajmljivanja
                .Include(i => i.Primerak)
                    .ThenInclude(p => p!.Knjiga)
                .Include(i => i.Clan)
                .FirstOrDefaultAsync(i =>
                    i.Primerak!.InventarskiBroj == primerakInventarskiBroj &&
                    i.Clan!.BrojClanskeKarte == clanBrojClanskeKarte &&
                    i.DatumIznajmljivanja.Year == datum.Year &&
                    i.DatumIznajmljivanja.Month == datum.Month &&
                    i.DatumIznajmljivanja.Day == datum.Day &&
                    i.DatumIznajmljivanja.Hour == datum.Hour &&
                    i.DatumIznajmljivanja.Minute == datum.Minute);

            if (iznajmljivanje == null)
                return NotFound("Iznajmljivanje nije pronađeno.");

            if (iznajmljivanje.DatumVracanja != null)
                return BadRequest("Iznajmljivanje je već vraćeno.");

            iznajmljivanje.DatumVracanja = DateTime.Now;
            iznajmljivanje.Primerak!.Status = (int)StatusPrimerka.Dostupno;

            var knjigaId = iznajmljivanje.Primerak.Knjiga?.ID;
            Rezervacija? sledecaRezervacija = null;

            if (knjigaId.HasValue)
            {
                sledecaRezervacija = await RezervacijaUtils.DodeliSledecuRezervacijuAsync(
                    Context, knjigaId.Value, iznajmljivanje.Primerak);
            }

            try
            {
                await Context.SaveChangesAsync();
                return Ok(new {
                    rokZaVracanje = iznajmljivanje.RokZaVracanje,
                    datumVracanja = iznajmljivanje.DatumVracanja,
                    sledecaRezervacijaID = sledecaRezervacija?.Id,
                    sledecaRezervacijaStatus = sledecaRezervacija == null
                        ? null
                        : ((RezervacijaStatus)sledecaRezervacija.Status).ToString()
                });

            }
            catch (Exception e)
            {
                return BadRequest($"Greška prilikom vraćanja iznajmljivanja: {e.Message}");
            }
        }


        [HttpPut]
        [Route("PromeniIznajmljivanje")]
        public async Task<ActionResult> PromeniIznajmljivanje(
            [FromBody] IznajmljivanjeDTO dto,
            [FromQuery] string primerakInventarskiBroj,
            [FromQuery] int clanBrojClanskeKarte,
            [FromQuery] string datumIznajmljivanja)
        {
            if (dto == null)
                return BadRequest("Podaci za iznajmljivanje nisu poslati.");

            if (string.IsNullOrWhiteSpace(primerakInventarskiBroj) || primerakInventarskiBroj.Length > 30)
                return BadRequest("Neispravan inventarski broj primerka!");

            if (clanBrojClanskeKarte < 100 || clanBrojClanskeKarte > 100000)
                return BadRequest("Broj članske karte nije u validnom opsegu!");

            if (string.IsNullOrWhiteSpace(datumIznajmljivanja))
                return BadRequest("Datum iznajmljivanja nije prosleđen.");

            if (!DateTime.TryParseExact(
                    datumIznajmljivanja,
                    "dd.MM.yyyy. HH:mm",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime datum))
            {
                return BadRequest("Datum iznajmljivanja nije u validnom formatu (dd.MM.yyyy. HH:mm).");
            }

            var iznajmljivanje = await Context.Iznajmljivanja
                .Include(i => i.Primerak)
                    .ThenInclude(p => p!.Knjiga)
                .Include(i => i.Clan)
                .FirstOrDefaultAsync(i => i.Primerak!.InventarskiBroj == primerakInventarskiBroj &&
                                        i.Clan!.BrojClanskeKarte == clanBrojClanskeKarte &&
                                        i.DatumIznajmljivanja.Year == datum.Year &&
                                        i.DatumIznajmljivanja.Month == datum.Month &&
                                        i.DatumIznajmljivanja.Day == datum.Day &&
                                        i.DatumIznajmljivanja.Hour == datum.Hour &&
                                        i.DatumIznajmljivanja.Minute == datum.Minute);

            if (iznajmljivanje == null)
                return NotFound("Iznajmljivanje sa prosleđenim podacima ne postoji.");

            bool jeVraceno = iznajmljivanje.DatumVracanja != null;
            int? knjigaOslobodjenogPrimerkaId = iznajmljivanje.Primerak?.Knjiga?.ID;
            Primerak? oslobodjeniPrimerak = null;

            if (dto.DatumVracanja.HasValue)
            {
                iznajmljivanje.DatumVracanja = dto.DatumVracanja;

                if (!jeVraceno && iznajmljivanje.Primerak != null)
                {
                    iznajmljivanje.Primerak.Status = (int)StatusPrimerka.Dostupno;
                    oslobodjeniPrimerak = iznajmljivanje.Primerak;
                }
            }
            else
            {
                if (jeVraceno &&
                    iznajmljivanje.Primerak != null &&
                    iznajmljivanje.Primerak.Status != (int)StatusPrimerka.Dostupno)
                {
                    return BadRequest("Primerak je u međuvremenu rezervisan ili iznajmljen i nije moguće ponovo otvoriti iznajmljivanje.");
                }

                iznajmljivanje.DatumVracanja = null;

                if (iznajmljivanje.Primerak != null)
                    iznajmljivanje.Primerak.Status = (int)StatusPrimerka.Iznajmljeno;
            }

            if (dto.DatumIznajmljivanja.HasValue)
            {
                iznajmljivanje.DatumIznajmljivanja = dto.DatumIznajmljivanja.Value;
            }
            else
            {
                return BadRequest("Unesite datum iznajmljivanja!");
            }

            if ((bool)dto.ProduziRok!)
                iznajmljivanje.RokZaVracanje = iznajmljivanje.RokZaVracanje.AddDays(14);

            if(iznajmljivanje.RokZaVracanje < iznajmljivanje.DatumIznajmljivanja.AddDays(14))
                iznajmljivanje.RokZaVracanje = iznajmljivanje.DatumIznajmljivanja.AddDays(14);

            if (dto.ClanBrojClanskeKarte != null)
            {
                if(dto.ClanBrojClanskeKarte != iznajmljivanje.Clan!.BrojClanskeKarte)
                {
                    if (dto.ClanBrojClanskeKarte < 100 || dto.ClanBrojClanskeKarte > 100000)
                        return BadRequest("Novi broj članske karte nije u validnom opsegu!");

                    var noviClan = await Context.Clanovi.FirstOrDefaultAsync(c => c.BrojClanskeKarte == dto.ClanBrojClanskeKarte);
                    if (noviClan == null)
                        return NotFound($"Član sa brojem članske karte {dto.ClanBrojClanskeKarte} ne postoji!");

                    if (noviClan.ClanarinaVaziDo < DateTime.Today)
                        return BadRequest("Članarina novog člana je istekla!");

                    bool imaPrekoracenih = await Context.Iznajmljivanja
                        .AnyAsync(i => i.Clan!.Id == noviClan.Id &&
                                    i.DatumVracanja == null &&
                                    i.RokZaVracanje < DateTime.Now);

                    if (imaPrekoracenih)
                        return BadRequest($"Član '{noviClan.ImePrezime}' trenutno ima iznajmljivanja koja nisu vraćena na vreme. Nije moguće izdati novu knjigu.");

                    iznajmljivanje.Clan = noviClan;

                }
                
            }
            else
            {
                return BadRequest("Unesite broj članske karte!");
            }

            if (!string.IsNullOrWhiteSpace(dto.PrimerakInventarskiBroj))
            {
                if(dto.PrimerakInventarskiBroj != iznajmljivanje.Primerak!.InventarskiBroj)
                {
                    if (dto.PrimerakInventarskiBroj.Length > 30)
                        return BadRequest("Novi inventarski broj primerka nije validan!");

                    var noviPrimerak = await Context.Primerci.FirstOrDefaultAsync(p => p.InventarskiBroj == dto.PrimerakInventarskiBroj);
                    if (noviPrimerak == null)
                        return NotFound($"Primerak sa inventarskim brojem '{dto.PrimerakInventarskiBroj}' ne postoji!");

                    if (noviPrimerak.Status != (int)StatusPrimerka.Dostupno)
                    {
                        string statusPoruka;
                        if (noviPrimerak.Status == (int)StatusPrimerka.Iznajmljeno)
                            statusPoruka = "Novi primerak je trenutno iznajmljen.";
                        else if (noviPrimerak.Status == (int)StatusPrimerka.Rezervisano)
                            statusPoruka = "Novi primerak je rezervisan i trenutno nije dostupan.";
                        else
                            statusPoruka = "Novi primerak je u reparaciji i trenutno nije dostupan.";

                        return BadRequest(statusPoruka);
                    }

                    iznajmljivanje.Primerak = noviPrimerak;

                    noviPrimerak.Status = (int)StatusPrimerka.Iznajmljeno;

                    var stariPrimerak = await Context.Primerci.FirstOrDefaultAsync(p => p.InventarskiBroj == primerakInventarskiBroj);
                    stariPrimerak!.Status = (int)StatusPrimerka.Dostupno;

                    if (oslobodjeniPrimerak == null && !iznajmljivanje.DatumVracanja.HasValue)
                        oslobodjeniPrimerak = stariPrimerak;

                }
                
            }
            else
            {
                return BadRequest("Unesite inventarski broj primerka!");
            }

            if(iznajmljivanje.DatumIznajmljivanja > DateTime.Now)
            {
                return BadRequest("Datum iznajmljivanja ne može biti u budućnosti!");
            }

            if(iznajmljivanje.DatumVracanja.HasValue && iznajmljivanje.DatumVracanja > DateTime.Today)
            {
                return BadRequest("Datum vraćanja ne može biti u budućnosti!");
            }

            if(iznajmljivanje.DatumVracanja.HasValue && iznajmljivanje.DatumVracanja!.Value.AddDays(1) < iznajmljivanje.DatumIznajmljivanja)
            {
                return BadRequest("Datum vraćanja ne može biti pre datuma iznajmljivanja!");
            }

            if (oslobodjeniPrimerak != null && knjigaOslobodjenogPrimerkaId.HasValue)
            {
                await RezervacijaUtils.DodeliSledecuRezervacijuAsync(
                    Context, knjigaOslobodjenogPrimerkaId.Value, oslobodjeniPrimerak);
            }

            try
            {
                await Context.SaveChangesAsync();
                return Ok("Iznajmljivanje uspešno ažurirano!");
            }
            catch (Exception e)
            {
                return BadRequest($"Greška prilikom ažuriranja iznajmljivanja: {e.Message}");
            }
        }

        [HttpDelete]
        [Route("IzbrisiIznajmljivanje")]
        public async Task<ActionResult> IzbrisiIznajmljivanje(
            [FromQuery] string primerakInventarskiBroj,
            [FromQuery] int clanBrojClanskeKarte,
            [FromQuery] string datumIznajmljivanja)
        {
            if (string.IsNullOrWhiteSpace(primerakInventarskiBroj) || primerakInventarskiBroj.Length > 30)
                return BadRequest("Inventarski broj primerka nije validan.");

            if (clanBrojClanskeKarte < 100 || clanBrojClanskeKarte > 100000)
                return BadRequest("Broj članske karte nije validan.");

            if (!DateTime.TryParseExact(
                    datumIznajmljivanja,
                    "dd.MM.yyyy. HH:mm",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime datum))
            {
                return BadRequest("Datum iznajmljivanja nije u validnom formatu (dd.MM.yyyy HH:mm).");
            }

            var iznajmljivanje = await Context.Iznajmljivanja
                .Include(i => i.Primerak)
                .Include(i => i.Clan)
                .FirstOrDefaultAsync(i =>
                    i.Primerak!.InventarskiBroj == primerakInventarskiBroj &&
                    i.Clan!.BrojClanskeKarte == clanBrojClanskeKarte &&
                    i.DatumIznajmljivanja.Year == datum.Year &&
                    i.DatumIznajmljivanja.Month == datum.Month &&
                    i.DatumIznajmljivanja.Day == datum.Day &&
                    i.DatumIznajmljivanja.Hour == datum.Hour &&
                    i.DatumIznajmljivanja.Minute == datum.Minute);

            if (iznajmljivanje == null)
                return NotFound("Iznajmljivanje nije pronađeno.");

            if (iznajmljivanje.DatumVracanja == null)
                return BadRequest("Iznajmljivanje ne može biti obrisano jer knjiga još uvek nije vraćena.");

            try
            {
                Context.Iznajmljivanja.Remove(iznajmljivanje);
                await Context.SaveChangesAsync();
                return Ok("Iznajmljivanje je uspešno izbrisano.");
            }
            catch (Exception e)
            {
                return BadRequest($"Greška prilikom brisanja iznajmljivanja: {e.Message}");
            }
        }




    }
}





