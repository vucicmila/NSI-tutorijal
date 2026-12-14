using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using BibliotekaWebApp.Utils;

namespace BibliotekaWebApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BibliotekarController : ControllerBase
    {
        public BibliotekaContext Context { get; set; }

        public BibliotekarController(BibliotekaContext context)
        {
            Context = context;
        }

        [Route("PreuzmiBibliotekare")]
        [HttpGet]
        public async Task<ActionResult> PreuzmiBibliotekare()
        {
            try
            {
                return Ok(await Context.Bibliotekari.OrderBy(p => p.ImePrezime)
                            .Select(p => new Bibliotekar
                            {
                                ID = p.ID,
                                JBR = p.JBR,
                                ImePrezime = p.ImePrezime,
                                JMBG = p.JMBG,
                                DatumRodjenja = p.DatumRodjenja,
                                Pol = p.Pol,
                                Grad = p.Grad,
                                Adresa = p.Adresa,
                                DatumZaposljenja = p.DatumZaposljenja,
                                TrenutnoZaposljen = p.TrenutnoZaposljen,
                                Plata = p.Plata,
                                Telefon = p.Telefon,
                                Email = p.Email,
                                Lozinka = p.Lozinka
                            })
                            .ToListAsync());
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [Route("PreuzmiBibliotekara/{jbr}")]
        [HttpGet]
        public async Task<ActionResult> PreuzmiBibliotekara(int jbr)
        {
            if (jbr < 1000 || jbr > 10000)
            {
                return BadRequest("Neispravan JBR!");
            }

            var vracen = await Context.Bibliotekari
                              .Where(p => p.JBR == jbr)
                              .FirstOrDefaultAsync();

            if (vracen == null)
            {
                return BadRequest("Bibliotekar sa unetim JBR ne postoji!");
            }

            try
            {
              return Ok(vracen);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("NajveciJBR")]
        public async Task<ActionResult<int>> GetNajveciJBR()
        {
            try
            {
                if (!await Context.Bibliotekari.AnyAsync())
                    return Ok(1000);

                int? najveci = await Context.Bibliotekari.MaxAsync(b => b.JBR);
                return Ok(najveci);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("ProveriBibliotekara")]
        [HttpPost]
        public async Task<ActionResult> ProveriBibliotekara([FromBody] LoginBibliotekarDTO dto)
        {
            if (dto.JBR < 1000 || dto.JBR > 9999)
                 return BadRequest("Pogrešan JBR ili lozinka!");

            if (string.IsNullOrWhiteSpace(dto.Lozinka))
                 return BadRequest("Pogrešan JBR ili lozinka!");

            var bibliotekar = await Context.Bibliotekari
                .Where(b => b.JBR == dto.JBR)
                .FirstOrDefaultAsync();

            if (bibliotekar == null)
                return BadRequest("Pogrešan JBR ili lozinka!");

            var decrypted = AesEncryption.Decrypt(bibliotekar.Lozinka!);

            if (decrypted != dto.Lozinka)
                return BadRequest("Pogrešan JBR ili lozinka!");

            return Ok(new
            {
                ImePrezime = bibliotekar.ImePrezime
            });
        }


        [HttpGet]
        [Route("PreuzmiLozinku/{jbr}")]
        public async Task<ActionResult> PreuzmiLozinku(int jbr)
        {
            var bibliotekar = await Context.Bibliotekari
                .Where(b => b.JBR == jbr)
                .FirstOrDefaultAsync();

            if (bibliotekar == null)
                return BadRequest("Bibliotekar ne postoji!");

            var decrypted = AesEncryption.Decrypt(bibliotekar.Lozinka!);

            return Ok(new { lozinka = decrypted });
        }


        [Route("DodajBibliotekara")]
        [HttpPost]
        public async Task<ActionResult> DodajBibliotekara([FromBody] Bibliotekar bibliotekar)
        {
            var vracen = Context.Bibliotekari.Where(p => p.JBR == bibliotekar.JBR).FirstOrDefault();

            if (vracen != null)
            {
                return BadRequest("Bibliotekar sa unetim JBR već postoji!");
            }

            if (Context.Bibliotekari.Any(b => b.Email == bibliotekar.Email))
            {
                return BadRequest("Email je već u upotrebi!");
            }

            if (Context.Bibliotekari.Any(b => b.Telefon == bibliotekar.Telefon))
            {
                return BadRequest("Telefon je već u upotrebi!");
            }

            if (Context.Bibliotekari.Any(b => b.JMBG == bibliotekar.JMBG))
            {
                return BadRequest("JMBG je već u upotrebi!");
            }

            if (string.IsNullOrWhiteSpace(bibliotekar.ImePrezime) || bibliotekar.ImePrezime.Length > 50)
            {
                return BadRequest("Nevalidno ime!");
            }

            if (string.IsNullOrWhiteSpace(bibliotekar.JMBG) || bibliotekar.JMBG.Length != 13)
            {
                return BadRequest("Nevalidan JMBG!");
            }

            if (bibliotekar.DatumRodjenja == default(DateTime))
            {
                return BadRequest("Datum rođenja je nevalidan!");
            }

            if (bibliotekar.DatumRodjenja > DateTime.Now)
            {
                return BadRequest("Datum rođenja ne može biti u budućnosti!");
            }

            if (string.IsNullOrWhiteSpace(bibliotekar.Pol) || bibliotekar.Pol.Length != 1
                || (bibliotekar.Pol != "M" && bibliotekar.Pol != "Ž"))
            {
                return BadRequest("Nevalidan pol!");
            }

            if (string.IsNullOrWhiteSpace(bibliotekar.Grad) || bibliotekar.Grad.Length > 50)
            {
                return BadRequest("Nevalidan grad!");
            }

            if (string.IsNullOrWhiteSpace(bibliotekar.Adresa) || bibliotekar.Adresa.Length > 100)
            {
                return BadRequest("Nevalidna adresa!");
            }

            if (bibliotekar.DatumZaposljenja == default(DateTime))
            {
                return BadRequest("Datum zapošljenja nije validan!");
            }

            if (bibliotekar.DatumZaposljenja > DateTime.Now)
            {
                return BadRequest("Datum zapošljenja ne može biti u budućnosti!");
            }

            var minimalniDatum = bibliotekar.DatumRodjenja.AddYears(16); 

            if (bibliotekar.DatumZaposljenja < minimalniDatum)
            {
                return BadRequest("Bibliotekar ne može biti zapošljen pre navršenih 16 godina!");
            }

            if (string.IsNullOrWhiteSpace(bibliotekar.TrenutnoZaposljen) || bibliotekar.TrenutnoZaposljen.Length != 2
                || (bibliotekar.TrenutnoZaposljen != "Da" && bibliotekar.TrenutnoZaposljen != "Ne"))
            {
                return BadRequest("Nevalidan unos trenutnog statusa zapošljenja!");
            }

            if (bibliotekar.Plata <= 0)
            {
                return BadRequest("Nevalidna plata!");
            }

            if (string.IsNullOrWhiteSpace(bibliotekar.Telefon) 
                || (bibliotekar.Telefon.Length != 9 && bibliotekar.Telefon.Length != 10))
            {
                return BadRequest("Nevalidan telefon!");
            }

            if (string.IsNullOrWhiteSpace(bibliotekar.Email) || !Helper.IsValidEmail(bibliotekar.Email))
            {
                return BadRequest("Email adresa nije validna!");
            }

            if (Context.Bibliotekari.Any(b => b.Email == bibliotekar.Email))
            {
                return BadRequest("Email je već u upotrebi!");
            }

            if (string.IsNullOrWhiteSpace(bibliotekar.Lozinka) || bibliotekar.Lozinka.Length < 3)
            {
                return BadRequest("Nevalidna lozinka!");
            }

            bibliotekar.Lozinka = AesEncryption.Encrypt(bibliotekar.Lozinka);

            try
            {
                Context.Bibliotekari.Add(bibliotekar);
                await Context.SaveChangesAsync();
                return Ok($"Bibliotekar je dodat! ID je: {bibliotekar.ID}");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("PromeniBibliotekara/{jbr}")]
        [HttpPut]
        public async Task<ActionResult> PromeniBibliotekara(int jbr, [FromBody] BibliotekarDTO dto)
        {
            var bibliotekar = await Context.Bibliotekari
                .Where(b => b.JBR == jbr)
                .FirstOrDefaultAsync();

            if (bibliotekar == null)
            {
                return BadRequest("Bibliotekar nije pronađen!");
            }

            if (string.IsNullOrWhiteSpace(dto.ImePrezime))
            {
                return BadRequest("Unesite ime i prezime!");
            }

            if (string.IsNullOrWhiteSpace(dto.JMBG))
            {
                return BadRequest("Unesite JMBG!");
            }

            if (!dto.DatumRodjenja.HasValue)
            {
                return BadRequest("Unesite datum rođenja!");
            }

            if (string.IsNullOrWhiteSpace(dto.Grad))
            {
                return BadRequest("Unesite grad!");
            }

            if (string.IsNullOrWhiteSpace(dto.Adresa))
            {
                return BadRequest("Unesite adresu!");
            }

            if (!dto.DatumZaposljenja.HasValue)
            {
                return BadRequest("Unesite datum zapošljenja!");
            }

            if (!dto.Plata.HasValue)
            {
                return BadRequest("Unesite validnu platu!");
            }

            if (string.IsNullOrWhiteSpace(dto.Telefon))
            {
                return BadRequest("Unesite telefon!");
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                return BadRequest("Unesite email adresu!");
            }

            if (dto.ImePrezime != null)
            {
                if (string.IsNullOrWhiteSpace(dto.ImePrezime) || dto.ImePrezime.Length > 100)
                    return BadRequest("Nevalidno ime!");

                bibliotekar.ImePrezime = dto.ImePrezime;
            }

            if (dto.Grad != null)
            {
                if (dto.Grad.Length > 50)
                    return BadRequest("Nevalidan grad!");

                bibliotekar.Grad = dto.Grad;
            }

            if (dto.Adresa != null)
            {
                if (dto.Adresa.Length > 100)
                    return BadRequest("Nevalidna adresa!");

                bibliotekar.Adresa = dto.Adresa;
            }

            if (dto.JMBG != null)
            {
                if (dto.JMBG.Length != 13 || !dto.JMBG.All(char.IsDigit))
                    return BadRequest("Nevalidan JMBG!");

                if (Context.Bibliotekari.Any(b => b.JMBG == dto.JMBG && b.ID != bibliotekar.ID))
                    return BadRequest("JMBG je već u upotrebi!");

                bibliotekar.JMBG = dto.JMBG;
            }

            if (dto.DatumRodjenja.HasValue)
            {
                if (dto.DatumRodjenja.Value > DateTime.Now)
                    return BadRequest("Datum rođenja ne može biti u budućnosti!");

                var minDatumZaposljenja = dto.DatumRodjenja.Value.AddYears(16);

                if (bibliotekar.DatumZaposljenja < minDatumZaposljenja)
                    return BadRequest("Bibliotekar mora imati najmanje 16 godina u trenutku zapošljenja!");

                bibliotekar.DatumRodjenja = dto.DatumRodjenja.Value;
            }

            if (dto.Pol != null)
            {
                if (dto.Pol.Length != 1 || (dto.Pol != "M" && dto.Pol != "Ž"))
                    return BadRequest("Nevalidan pol!");

                bibliotekar.Pol = dto.Pol;
            }

            if (dto.Telefon != null)
            {
                if (dto.Telefon.Length != 9 && dto.Telefon.Length != 10)
                    return BadRequest("Nevalidan telefon!");

                if (Context.Bibliotekari.Any(b => b.Telefon == dto.Telefon && b.ID != bibliotekar.ID))
                    return BadRequest("Telefon je već u upotrebi!");

                bibliotekar.Telefon = dto.Telefon;
            }

            if (dto.Email != null)
            {
                if (string.IsNullOrWhiteSpace(dto.Email) || !Helper.IsValidEmail(dto.Email))
                    return BadRequest("Email adresa nije validna!");

                if (Context.Bibliotekari.Any(b => b.Email == dto.Email && b.ID != bibliotekar.ID))
                    return BadRequest("Email je već u upotrebi!");

                bibliotekar.Email = dto.Email;
            }


            if (dto.Plata.HasValue)
            {
                if (dto.Plata <= 0)
                    return BadRequest("Nevalidna plata!");

                bibliotekar.Plata = dto.Plata.Value;
            }

            if (dto.TrenutnoZaposljen != null)
            {
                if (dto.TrenutnoZaposljen != "Da" && dto.TrenutnoZaposljen != "Ne")
                    return BadRequest("Nevalidan unos!");

                bibliotekar.TrenutnoZaposljen = dto.TrenutnoZaposljen;
            }

            if (dto.DatumZaposljenja.HasValue)
            {
                var minDatum = bibliotekar.DatumRodjenja.AddYears(16);

                if (dto.DatumZaposljenja < minDatum)
                    return BadRequest("Bibliotekar ne može biti zapošljen pre navršenih 16 godina!");

                bibliotekar.DatumZaposljenja = dto.DatumZaposljenja.Value;
            }

            if (dto.Lozinka != null)
            {
                if (dto.Lozinka.Length < 3)
                    return BadRequest("Nevalidna lozinka!");

                bibliotekar.Lozinka = AesEncryption.Encrypt(dto.Lozinka);

            }

            try
            {
                await Context.SaveChangesAsync();
                return Ok("Bibliotekar uspešno ažuriran!");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("ObrisiBibliotekara/{jbr}")]
        [HttpDelete]
        public async Task<ActionResult> ObrisiBibliotekara(int jbr)
        {
            try
            {
                var bibliotekar = await Context.Bibliotekari
                    .Where(p => p.JBR == jbr)
                    .FirstOrDefaultAsync();

                if (bibliotekar == null)
                {
                    return BadRequest("Bibliotekar sa datim JBR ne postoji!");
                }

                Context.Bibliotekari.Remove(bibliotekar);
                await Context.SaveChangesAsync();

                return Ok($"Bibliotekar sa JBR {jbr} je uspešno obrisan.");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

    }
}
