using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using BibliotekaWebApp.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;

namespace BibliotekaWebApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PrimerakController : ControllerBase
    {
        public BibliotekaContext Context { get; set; }

        public PrimerakController(BibliotekaContext context)
        {
            Context = context;
        }

        [HttpGet("PreuzmiSvePrimerke")]
        public async Task<ActionResult> PreuzmiSvePrimerke()
        {
            try
            {
                var primerci = await Context.Primerci
                    .Include(p => p.Knjiga)
                        .ThenInclude(k => k!.Autor)
                    .Include(p => p.Knjiga)
                        .ThenInclude(k => k!.Zanr)
                    .OrderBy(p=>p.Knjiga!.ISBN)
                    .ThenBy(p=>p.InventarskiBroj)
                    .Select(p => new
                    {
                        p.ID,
                        p.InventarskiBroj,
                        p.DatumNabavke,
                        Status = p.Status.ToString(),

                        Knjiga = new
                        {
                            p.Knjiga!.ID,
                            p.Knjiga.Naziv,
                            p.Knjiga.ISBN,

                            Autor = p.Knjiga.Autor!.ImePrezime,
                            Zanr = p.Knjiga.Zanr!.Naziv
                        }
                    })
                    .ToListAsync();

                if (primerci.Count == 0)
                    return Ok("Ne postoji nijedan primerak u bazi.");

                return Ok(primerci);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet("PreuzmiSvePrimerkeKnjige/{isbn}")]
        public async Task<ActionResult> PreuzmiSvePrimerkeKnjige(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return BadRequest("ISBN nije ispravan!");

            try
            {
                var knjiga = await Context.Knjige
                    .FirstOrDefaultAsync(k => k.ISBN == isbn);

                if (knjiga == null)
                    return Ok(new object[0]); 

                var primerci = await Context.Primerci
                    .Include(p => p.Knjiga)
                    .Where(p => p.Knjiga!.ID == knjiga.ID)
                    .OrderBy(p=>p.InventarskiBroj)
                    .Select(p => new
                    {
                        p.ID,
                        p.InventarskiBroj,
                        p.DatumNabavke,
                        Status = p.Status.ToString(),

                        Knjiga = new
                        {
                            p.Knjiga!.ID,
                            p.Knjiga.Naziv,
                            p.Knjiga.ISBN,

                            Autor = p.Knjiga.Autor!.ImePrezime,
                            Zanr = p.Knjiga.Zanr!.Naziv
                        }
                    })
                    .ToListAsync();

                
                return Ok(primerci);
            }
            catch (Exception e)
            {
                return BadRequest($"Greška: {e.Message}");
            }
        }

        [HttpGet("PreuzmiPrimerak/{inventarskiBroj}")]
        public async Task<ActionResult> PreuzmiPrimerak(string inventarskiBroj)
        {
            if (string.IsNullOrWhiteSpace(inventarskiBroj))
                return BadRequest("Inventarski broj nije ispravan!");

            try
            {
                var primerak = await Context.Primerci
                    .Include(p => p.Knjiga)
                    .Where(p => p.InventarskiBroj == inventarskiBroj)
                    .Select(p => new
                    {
                        p.ID,
                        p.InventarskiBroj,
                        p.DatumNabavke,
                        Status = p.Status.ToString(),
                        Knjiga = p.Knjiga == null ? null : new
                        {
                            p.Knjiga!.ID,
                            p.Knjiga.Naziv,
                            p.Knjiga.ISBN,

                            Autor = p.Knjiga.Autor!.ImePrezime,
                            Zanr = p.Knjiga.Zanr!.Naziv
                        }
                    })
                    .FirstOrDefaultAsync();

                

                return Ok(primerak);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("NajveciInventarskiBroj")]
        public async Task<ActionResult<int>> GetNajveciInventarskiBroj()
        {
            try
            {
                var brojevi = await Context.Primerci
                    .Select(p => p.InventarskiBroj)
                    .ToListAsync(); 

                var najveci = brojevi
                    .Select(b =>
                    {
                        bool ok = int.TryParse(b, out int n);
                        return ok ? n : (int?)null;
                    })
                    .Max();

                if (najveci == null)
                    return Ok(1000); 

                return Ok(najveci.Value);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost("DodajPrimerak")]
        public async Task<ActionResult> DodajPrimerak([FromBody] DodavanjePrimerakaDTO dto)
        {
            if (dto == null)
                return BadRequest("Podaci o primerku nisu poslati.");

            if (string.IsNullOrWhiteSpace(dto.InventarskiBroj))
                return BadRequest("Inventarski broj je obavezan.");

            if (dto.InventarskiBroj.Length > 30)
                return BadRequest("Inventarski broj ne sme biti duži od 30 karaktera.");

            var inventarskiPostoji = await Context.Primerci
                .AnyAsync(p => p.InventarskiBroj == dto.InventarskiBroj);

            if (inventarskiPostoji)
                return BadRequest("Primerak sa ovim inventarskim brojem već postoji.");

            if (dto.DatumNabavke == default)
                return BadRequest("Datum nabavke nije ispravan.");

            if (dto.DatumNabavke > DateTime.Now)
                return BadRequest("Datum nabavke ne može biti u budućnosti.");

            if (string.IsNullOrWhiteSpace(dto.KnjigaISBN))
                return BadRequest("ISBN knjige je obavezan.");

            var knjiga = await Context.Knjige
                .FirstOrDefaultAsync(k => k.ISBN == dto.KnjigaISBN);

            if (knjiga == null)
                return BadRequest("Knjiga sa datim ISBN-om ne postoji.");

            var primerak = new Primerak
            {
                InventarskiBroj = dto.InventarskiBroj,
                DatumNabavke = (DateTime)dto.DatumNabavke!,
                Status = (bool)dto.URestauraciji!
                    ? (int)StatusPrimerka.Restauracija 
                    : (int)StatusPrimerka.Dostupno,
                Knjiga = knjiga
            };

            try
            {
                Context.Primerci.Add(primerak);
                await Context.SaveChangesAsync();

                // Novi primerak se odmah može dodeliti rezervaciji koja čeka.
                await ObradiRezervacijeAsync();

                return Ok($"Primerak je uspešno dodat. ID: {primerak.ID}");
            }
            catch (Exception e)
            {
                return BadRequest($"Greška prilikom dodavanja primerka: {e.Message}");
            }
        }

        [HttpPut]
        [Route("PromeniPrimerak/{inventarskiBroj}")]
        public async Task<ActionResult> PromeniPrimerak(
            string inventarskiBroj,
            [FromBody] PrimerakDTO dto)
        {
            if (string.IsNullOrWhiteSpace(inventarskiBroj))
                return BadRequest("Inventarski broj nije ispravan!");

            if (dto == null)
                return BadRequest("Podaci nisu poslati!");

            var primerak = await Context.Primerci
                .Include(p => p.Knjiga)
                .FirstOrDefaultAsync(p => p.InventarskiBroj == inventarskiBroj);

            if (primerak == null)
                return NotFound("Primerak sa datim inventarskim brojem ne postoji!");

            if (primerak.Status == (int)StatusPrimerka.Rezervisano)
                return BadRequest("Primerak je rezervisan za preuzimanje i ne može se menjati.");

            if (dto.DatumNabavke > DateTime.Now)
                return BadRequest("Datum nabavke ne može biti u budućnosti!");

            if (primerak.Status == (int)StatusPrimerka.Iznajmljeno && dto.URestauraciji)
                return BadRequest("Primerak je trenutno iznajmljen i ne može biti poslat u restauraciju.");

            if(dto.DatumNabavke != null)
                primerak.DatumNabavke = (DateTime)dto.DatumNabavke;
            else
            {
                return BadRequest("Unesite datum nabavke!");
            }

            // Primerak koji je iznajmljen zadržava status do vraćanja, bez obzira na izmenu ostalih podataka.
            if (primerak.Status != (int)StatusPrimerka.Iznajmljeno)
            {
                primerak.Status = dto.URestauraciji
                    ? (int)StatusPrimerka.Restauracija
                    : (int)StatusPrimerka.Dostupno;
            }

            if (!string.IsNullOrWhiteSpace(dto.KnjigaISBN))
            {
                var knjiga = await Context.Knjige
                    .FirstOrDefaultAsync(k => k.ISBN == dto.KnjigaISBN);

                if (knjiga == null)
                    return BadRequest("Knjiga sa datim ISBN-om ne postoji!");

                primerak.Knjiga = knjiga;
            }
                
            else
            {
                return BadRequest("Unesite ISBN knjige!");
            }

            try
            {
                await Context.SaveChangesAsync();

                // Primerak je mogao preći u dostupno stanje, pa proveri rezervacije na čekanju.
                await ObradiRezervacijeAsync();

                return Ok("Primerak je uspešno ažuriran.");
            }
            catch (Exception e)
            {
                return BadRequest($"Greška prilikom izmene primerka: {e.Message}");
            }
        }


        [HttpDelete("IzbrisiPrimerak/{inventarskiBroj}")]
        public async Task<ActionResult> IzbrisiPrimerak(string inventarskiBroj)
        {
            if (string.IsNullOrWhiteSpace(inventarskiBroj))
                return BadRequest("Inventarski broj nije ispravan!");

            try
            {
                var primerak = await Context.Primerci
                    .FirstOrDefaultAsync(p => p.InventarskiBroj == inventarskiBroj);

                if (primerak == null)
                    return NotFound("Primerak sa datim inventarskim brojem ne postoji!");

                if (primerak.Status == (int)StatusPrimerka.Rezervisano)
                    return BadRequest("Primerak je rezervisan za preuzimanje i ne može biti obrisan.");

                // bool imaNevracena = await Context.Iznajmljivanja
                //     .AnyAsync(i =>
                //         i.Primerak != null &&
                //         i.Primerak.ID == primerak.ID &&
                //         i.DatumVracanja == null);

                bool imaNevracena = primerak.Status.Equals((int)StatusPrimerka.Iznajmljeno);

                if (imaNevracena)
                    return BadRequest("Primerak ne može biti obrisan jer ima aktivna (nevraćena) iznajmljivanja!");

                Context.Primerci.Remove(primerak);
                await Context.SaveChangesAsync();

                return Ok($"Primerak sa inventarskim brojem '{inventarskiBroj}' je uspešno obrisan.");
            }
            catch (Exception e)
            {
                return BadRequest($"Greška prilikom brisanja primerka: {e.Message}");
            }
        }

        private async Task ObradiRezervacijeAsync()
        {
            try
            {
                await RezervacijaProcessor.ObradiAsync(Context, DateTime.Now);
            }
            catch
            {
                // Automatska obrada će pokušati ponovo; glavna operacija ostaje uspešna.
            }
        }

    }

}