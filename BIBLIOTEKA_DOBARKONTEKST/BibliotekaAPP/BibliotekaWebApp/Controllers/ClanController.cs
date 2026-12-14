using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotekaWebApp.Utils;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;

namespace BibliotekaWebApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ClanController : ControllerBase
    {
        public BibliotekaContext Context { get; set; }

        public ClanController(BibliotekaContext context)
        {
            Context = context;
        }

        [Route("PreuzmiClanove")]
        [HttpGet]
        public async Task<ActionResult> PreuzmiClanove()
        {
            try
            {
                var clanovi = await Context.Clanovi
                    .OrderBy(c => c.BrojClanskeKarte)
                    .Select(c => new
                    {
                        c.BrojClanskeKarte,
                        c.ImePrezime,
                        c.Email,
                        c.Telefon,
                        c.Adresa,
                        c.DatumUclanjenja,
                        c.ClanarinaVaziDo,
                        c.BesplatnaClanarina
                    })
                    .ToListAsync();

                return Ok(clanovi);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("PreuzmiClana/{brclanskekarte}")]
        [HttpGet]
        public async Task<ActionResult> PreuzmiClana(int brclanskekarte)
        {
             try
            {
                var clan = await Context.Clanovi
                .Where(c => c.BrojClanskeKarte == brclanskekarte)
                .Select(c => new
                {
                    c.BrojClanskeKarte,
                    c.ImePrezime,
                    c.Email,
                    c.Telefon,
                    c.Adresa,
                    c.DatumUclanjenja,
                    c.ClanarinaVaziDo,
                    c.BesplatnaClanarina
                })
                .FirstOrDefaultAsync();

                if (clan == null)
                {
                    return NotFound("Član nije pronađen.");
                }

                return Ok(clan);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("PreuzmiClanaSaIznajmljivanjima/{brclanskekarte}")]
        [HttpGet]
        public async Task<ActionResult> PreuzmiClanaSaIznajmljivanjima(int brclanskekarte)
        {
            try
            {
                var clan = await Context.Clanovi
                    .Include(c => c.Iznajmljivanja!)
                        .ThenInclude(p=>p.Primerak)
                            .ThenInclude(k=>k!.Knjiga)
                    .Where(c => c.BrojClanskeKarte == brclanskekarte)
                    .Select(c => new
                    {
                        c.BrojClanskeKarte,
                        c.ImePrezime,
                        c.Email,
                        c.Telefon,
                        c.Adresa,
                        c.DatumUclanjenja,
                        c.ClanarinaVaziDo,
                        c.BesplatnaClanarina,
                        Iznajmljivanja = c.Iznajmljivanja!.Select(i => new
                        {
                            i.Id,
                            i.DatumIznajmljivanja,
                            i.RokZaVracanje,
                            i.DatumVracanja,
                            Primerak = new
                            {
                                i.Primerak!.ID,
                                i.Primerak.Knjiga!.Naziv
                            }
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (clan == null)
                    return NotFound("Član sa datim brojem članske karte nije pronađen.");

                return Ok(clan);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("PreuzmiClanovePoImenu/{imePrezime}")]
        [HttpGet]
        public async Task<ActionResult> PreuzmiClanovePoImenu(string imePrezime)
        {
            try
            {
                var clanovi = await Context.Clanovi
                    .Where(c => c.ImePrezime!.ToLower().Contains(imePrezime.ToLower()))
                    .Select(c => new
                    {
                        c.BrojClanskeKarte,
                        c.ImePrezime,
                        c.Email,
                        c.Telefon,
                        c.Adresa,
                        c.DatumUclanjenja,
                        c.ClanarinaVaziDo,
                        c.BesplatnaClanarina
                    })
                    .ToListAsync();

                if (!clanovi.Any())
                    return NotFound("Nije pronađen nijedan član sa datim imenom ili prezimenom.");

                return Ok(clanovi);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("PreuzmiClanoveSaIznajmljivanjimaPoImenu/{imePrezime}")]
        [HttpGet]
        public async Task<ActionResult> PreuzmiClanoveSaIznajmljivanjimaPoImenu(string imePrezime)
        {
            try
            {
                var clanovi = await Context.Clanovi
                    .Include(c => c.Iznajmljivanja!)
                        .ThenInclude(p => p.Primerak)
                            .ThenInclude(k => k!.Knjiga)
                    .Where(c => c.ImePrezime!.ToLower().Contains(imePrezime.ToLower()))
                    .Select(c => new
                    {
                        c.BrojClanskeKarte,
                        c.ImePrezime,
                        c.Email,
                        c.Telefon,
                        c.Adresa,
                        c.DatumUclanjenja,
                        c.ClanarinaVaziDo,
                        c.BesplatnaClanarina,
                        Iznajmljivanja = c.Iznajmljivanja!.Select(i => new
                        {
                            i.Id,
                            i.DatumIznajmljivanja,
                            i.RokZaVracanje,
                            i.DatumVracanja,
                            Primerak = new
                            {
                                i.Primerak!.ID,
                                i.Primerak.Knjiga!.Naziv
                            }
                        }).ToList()
                    })
                    .ToListAsync();

                if (!clanovi.Any())
                    return NotFound("Nije pronađen nijedan član sa datim imenom ili prezimenom.");

                return Ok(clanovi);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [HttpGet]
        [Route("NajveciBrojClanskeKarte")]
        public async Task<ActionResult<int>> GetNajveciBrojClanskeKarte()
        {
            try
            {
                int? najveci = await Context.Clanovi
                                        .MaxAsync(b => (int?)b.BrojClanskeKarte);

                if (najveci == null)
                    return Ok(100);

                return Ok(najveci.Value);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("DodajClana/{brclanskekarte}")]
        [HttpPost]
        public async Task<ActionResult> DodajClana(int brclanskekarte, [FromBody] ClanDTO dto)
        {
            if (dto == null)
                return BadRequest("Nevalidan unos!");

            if (await Context.Clanovi.AnyAsync(c => c.BrojClanskeKarte == brclanskekarte))
                return BadRequest("Član sa ovim brojem članske karte već postoji!");

            if (brclanskekarte < 100 || brclanskekarte > 100000)
                return BadRequest("Nevalidan broj članske karte!");

            if (!string.IsNullOrWhiteSpace(dto.ImePrezime))
            {
                if(dto.ImePrezime.Length > 100)
                    return BadRequest("Nevalidno ime!");
            }
            else
            {
                return BadRequest("Unesite ime i prezime!");
            }

            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                if (await Context.Clanovi.AnyAsync(c => c.Email == dto.Email))
                    return BadRequest("Član sa ovim email-om već postoji!");

                if (dto.Email.Length > 100 || !Helper.IsValidEmail(dto.Email))
                    return BadRequest("Nevalidna email adresa!");
            }
            else
            {
                dto.Email = null;
            }

            if (!string.IsNullOrWhiteSpace(dto.Telefon))
            {
                dto.Telefon = dto.Telefon.Trim();

                if (await Context.Clanovi.AnyAsync(c => c.Telefon == dto.Telefon))
                    return BadRequest("Član sa ovim telefonom već postoji!");
                
                if(dto.Telefon.Length != 9 && dto.Telefon.Length != 10)
                    return BadRequest("Nevalidan telefon!");
            }
            else
            {
                return BadRequest("Unesite telefon!");
            }
           
            if (!string.IsNullOrWhiteSpace(dto.Adresa) && dto.Adresa.Length > 150)
                return BadRequest("Nevalidna adresa!");
            else
            {
                dto.Adresa = null;
            }

            if (!dto.DatumUclanjenja.HasValue)
            {
                return BadRequest("Unesite datum učlanjenja!");
            }
            else
            {
                if(dto.DatumUclanjenja == default(DateTime) || dto.DatumUclanjenja > DateTime.Now)
                    return BadRequest("Nevalidan datum učlanjenja!");
            }

            if (!dto.ClanarinaVaziDo.HasValue)
            {
                return BadRequest("Unesite datum važenja članarine!");
            }
            else
            {
                if (dto.ClanarinaVaziDo == default(DateTime) || dto.ClanarinaVaziDo < dto.DatumUclanjenja)
                    return BadRequest("Nevalidan datum važenja članarine!");

            }

            if (string.IsNullOrWhiteSpace(dto.BesplatnaClanarina) || (dto.BesplatnaClanarina != "Da" && dto.BesplatnaClanarina != "Ne"))
                return BadRequest("Besplatna članarina mora biti 'Da' ili 'Ne'!");

            var clan = new Clan
            {
                BrojClanskeKarte = brclanskekarte,
                ImePrezime = dto.ImePrezime,
                Email = dto.Email,
                Telefon = dto.Telefon,
                Adresa = dto.Adresa,
                DatumUclanjenja = dto.DatumUclanjenja!.Value,
                BesplatnaClanarina = dto.BesplatnaClanarina,
                ClanarinaVaziDo = dto.ClanarinaVaziDo!.Value
            };

            try
            {
                Context.Clanovi.Add(clan);
                await Context.SaveChangesAsync();
                return Ok($"Član je dodat! ID je: {clan.Id}");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        [Route("ObnoviClanarinu/{brclanskekarte}")]
        public async Task<ActionResult> ObnoviClanarinu(int brclanskekarte)
        {
            var clan = await Context.Clanovi
                .FirstOrDefaultAsync(c => c.BrojClanskeKarte == brclanskekarte);

            if (clan == null)
                return BadRequest("Član sa datim brojem članske karte ne postoji!");

            var danas = DateTime.Now.Date;

            clan.ClanarinaVaziDo = danas.AddYears(1);

            try
            {
                await Context.SaveChangesAsync();
                return Ok(new
                {
                    clanarinaVaziDo = clan.ClanarinaVaziDo
                });
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("PromeniClana/{brclanskekarte}")]
        [HttpPut]
        public async Task<ActionResult> PromeniClana(int brclanskekarte, [FromBody] ClanDTO dto)
        {
            var clan = await Context.Clanovi.FirstOrDefaultAsync(c => c.BrojClanskeKarte == brclanskekarte);

            if (clan == null)
                return BadRequest("Član sa datim brojem članske karte ne postoji!");

            if (!string.IsNullOrWhiteSpace(dto.ImePrezime))
            {
                if (dto.ImePrezime.Length > 100)
                    return BadRequest("Nevalidno ime!");
                clan.ImePrezime = dto.ImePrezime;
            }
            else
            {
                return BadRequest("Unesite ime i prezime!");
            }

            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                if (dto.Email.Length > 100 || !Helper.IsValidEmail(dto.Email))
                    return BadRequest("Email adresa nije validna!");

                if (await Context.Clanovi.AnyAsync(
                    c => c.Email == dto.Email && c.BrojClanskeKarte != brclanskekarte))
                    return BadRequest("Član sa ovim email-om već postoji!");

                clan.Email = dto.Email;
            }
            else
            {
                clan.Email = null;
            }


            if (!string.IsNullOrWhiteSpace(dto.Telefon))
            {
                var noviTelefon = dto.Telefon.Trim();

                if (noviTelefon != clan.Telefon)
                {
                    if (noviTelefon.Length != 9 && noviTelefon.Length != 10)
                        return BadRequest("Neispravan telefon!");

                    if (await Context.Clanovi.AnyAsync(
                        c => c.Telefon == noviTelefon && c.BrojClanskeKarte != brclanskekarte))
                        return BadRequest("Član sa ovim telefonom već postoji!");

                    clan.Telefon = noviTelefon;
                }
            }
            else
            {
                return BadRequest("Unesite telefon!");
            }

            if (!string.IsNullOrWhiteSpace(dto.Adresa))
            {
                if (dto.Adresa.Length > 150)
                    return BadRequest("Neispravna adresa!");
                clan.Adresa = dto.Adresa;
            }
            else
            {
                clan.Adresa = null;
            }

            if (dto.DatumUclanjenja.HasValue)
            {
                if (dto.DatumUclanjenja.Value > DateTime.Now)
                    return BadRequest("Datum učlanjenja ne može biti u budućnosti!");

                if (dto.DatumUclanjenja.Value > clan.ClanarinaVaziDo)
                    return BadRequest("Datum učlanjenja ne može biti posle datuma do kada članarina važi!");

                clan.DatumUclanjenja = dto.DatumUclanjenja.Value;
            }
            else
            {
                return BadRequest("Unesite datum učlanjenja!");
            }

            if (dto.ClanarinaVaziDo.HasValue)
            {
                if (dto.ClanarinaVaziDo.Value < clan.DatumUclanjenja)
                    return BadRequest("Datum do kada članarina važi ne može biti pre datuma učlanjenja!");
                clan.ClanarinaVaziDo = dto.ClanarinaVaziDo.Value;
            }
            else
            {
                return BadRequest("Unesite datum do kada važi članarina!");
            }

            if (!string.IsNullOrWhiteSpace(dto.BesplatnaClanarina))
            {
                if (dto.BesplatnaClanarina != "Da" && dto.BesplatnaClanarina != "Ne")
                    return BadRequest("Besplatna članarina mora biti 'Da' ili 'Ne'!");
                clan.BesplatnaClanarina = dto.BesplatnaClanarina;
            }

            try
            {
                await Context.SaveChangesAsync();
                return Ok("Član uspešno ažuriran!");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("ObrisiClana/{brclanskekarte}")]
        [HttpDelete]
        public async Task<ActionResult> ObrisiClana(int brclanskekarte)
        {
            var clan = await Context.Clanovi
                .Include(c => c.Iznajmljivanja)
                .Include(c => c.Rezervacije)
                .Where(c => c.BrojClanskeKarte == brclanskekarte)
                .FirstOrDefaultAsync();

            if (clan == null)
            {
                return NotFound("Član sa datim brojem članske karte nije pronađen!");
            }

            if (clan.Iznajmljivanja != null && clan.Iznajmljivanja.Any(i => i.DatumVracanja == null))
            {
                return BadRequest("Član ne može biti obrisan jer ima iznajmljene knjige koje nisu vraćene!");
            }

            if (clan.Rezervacije != null && clan.Rezervacije.Any(r =>
                    r.Status == StatusRezervacije.NaCekanju
                    || r.Status == StatusRezervacije.SpremnaZaPreuzimanje))
            {
                return BadRequest("Član ne može biti obrisan jer ima aktivne rezervacije!");
            }

            try
            {
                if (clan.Iznajmljivanja != null)
                {
                    Context.Iznajmljivanja.RemoveRange(clan.Iznajmljivanja);
                }

                if (clan.Rezervacije != null)
                {
                    Context.Rezervacije.RemoveRange(clan.Rezervacije);
                }

                Context.Clanovi.Remove(clan);

                await Context.SaveChangesAsync();

                return Ok($"Član sa brojem članske karte {brclanskekarte} i sva njegova iznajmljivanja su uspešno obrisani.");
            }
            catch (Exception e)
            {
                return BadRequest($"Došlo je do greške prilikom brisanja člana: {e.Message}");
            }
        }





        
    }
}