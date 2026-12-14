using System;
using System.Linq;
using System.Threading.Tasks;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;

namespace BibliotekaWebApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AutorController : ControllerBase
    {
        public BibliotekaContext Context { get; set; }

        public AutorController(BibliotekaContext context)
        {
            Context = context;
        }

        [Route("PreuzmiSveAutore")]
        [HttpGet]
        public async Task<ActionResult> PreuzmiSveAutore()
        {
            try
            {
                return Ok(await Context.Autori.OrderBy(p => p.ImePrezime)
                                .Select(p => new
                                {
                                    ImePrezime = p.ImePrezime,
                                    DatumRodjenja = p.DatumRodjenja,
                                    DatumSmrti = p.DatumSmrti,
                                    DrzavaRodjenja = p.DrzavaRodjenja,
                                    MestoRodjenja = p.MestoRodjenja,
                                    Biografija = p.Biografija
                                })   
                                .ToListAsync());
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("PreuzmiAutora")]
        [HttpGet]
        public async Task<ActionResult> PreuzmiAutora([FromQuery]string imeprez)
        {
            if (string.IsNullOrWhiteSpace(imeprez) || imeprez.Length > 100)
            {
                return BadRequest("Pogresan Naziv!");
            }
            try
            {
                var rezultat = await Context.Autori
                        .Where(a => a.ImePrezime!.Contains(imeprez)) 
                        .OrderBy(a => a.ImePrezime)
                        .Select(a => new
                        {
                            ImePrezime = a.ImePrezime,
                            DatumRodjenja = a.DatumRodjenja,
                            DatumSmrti = a.DatumSmrti,
                            DrzavaRodjenja = a.DrzavaRodjenja,
                            MestoRodjenja = a.MestoRodjenja,
                            Biografija = a.Biografija
                        })
                        .ToListAsync();

                
                return Ok(rezultat);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [Route("DodajAutora")]
        [HttpPost]
        public async Task<ActionResult> DodajAutora([FromBody] AutorDTO dto)
        {
            var vracen = Context.Autori.Where(p => p.ImePrezime == dto.ImePrezime).FirstOrDefault();

            if (vracen != null)
            {
                return BadRequest("Autor već postoji!");
            }

            if (string.IsNullOrWhiteSpace(dto.ImePrezime) || dto.ImePrezime.Length > 100)
            {
                return BadRequest("Nevalidno ime i prezime!");
            }

            if (string.IsNullOrWhiteSpace(dto.DrzavaRodjenja) || dto.DrzavaRodjenja.Length > 50)
            {
                return BadRequest("Nevalidna država rođenja!");
            }

            if (dto.MestoRodjenja?.Length > 50)
            {
                return BadRequest("Nevalidno mesto rođenja!");
            }

            if (dto.Biografija?.Length > 2000)
            {
                return BadRequest("Nevalidna biografija!");
            }

            if (!dto.DatumRodjenja.HasValue)
            {
                return BadRequest("Unesite datum rođenja!");
            }

            if (dto.DatumRodjenja == default(DateTime))
            {
                return BadRequest("Nevalidan datum rođenja!");
            }

            if (dto.DatumRodjenja > DateTime.Now)
            {
                return BadRequest("Datum rođenja ne može biti u budućnosti!");
            }

            if (dto.DatumSmrti != null)
            {
                if (dto.DatumSmrti <= dto.DatumRodjenja)
                {
                    return BadRequest("Datum smrti mora biti posle datuma rođenja!");
                }

                if (dto.DatumSmrti > DateTime.Now)
                {
                    return BadRequest("Datum smrti ne može biti u budućnosti!");
                }
            }
            

            if (string.IsNullOrWhiteSpace(dto.MestoRodjenja))
            {
                dto.MestoRodjenja = null;
            }

            if (string.IsNullOrWhiteSpace(dto.Biografija))
            {
                dto.Biografija = null;
            }

            var autor = new Autor
            {
                ImePrezime = dto.ImePrezime,
                DatumRodjenja = dto.DatumRodjenja!.Value, 
                DatumSmrti = dto.DatumSmrti,            
                DrzavaRodjenja = dto.DrzavaRodjenja,
                MestoRodjenja = dto.MestoRodjenja,
                Biografija = dto.Biografija
            };


            try
            {
                Context.Autori.Add(autor);
                await Context.SaveChangesAsync();
                return Ok($"Autor je dodat! ID je: {autor.ID}");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("PromeniAutora/{staroIme}")]
        [HttpPut]
        public async Task<ActionResult> PromeniAutora(string staroIme,[FromBody] AutorDTO dto)
        {
            if (string.IsNullOrWhiteSpace(staroIme) || staroIme.Length > 100)
                return BadRequest("Nevalidno ime i prezime autora!");

            var autor = await Context.Autori
                .Where(a => a.ImePrezime == staroIme)
                .FirstOrDefaultAsync();

            if (autor == null)
                return BadRequest("Autor ne postoji!");

            if (!string.IsNullOrWhiteSpace(dto.ImePrezime))
            {
                if (dto.ImePrezime.Length > 100)
                    return BadRequest("Ime i prezime je predugačko!");

                var postoji = await Context.Autori
                    .Where(a => a.ImePrezime == dto.ImePrezime && a.ID != autor.ID)
                    .AnyAsync();

                if (postoji)
                    return BadRequest("Autor sa datim imenom već postoji!");

                autor.ImePrezime = dto.ImePrezime;
            }
            else
            {
                return BadRequest("Unesite ime i prezime autora!");
            }

            if (dto.DrzavaRodjenja != null)
            {
                if (dto.DrzavaRodjenja.Length > 50)
                    return BadRequest("Nevalidna država rođenja!");

                autor.DrzavaRodjenja = dto.DrzavaRodjenja;
            }
            else
            {
                return BadRequest("Unesite državu rođenja autora!");
            }

            if (dto.MestoRodjenja != null)
            {
                if (dto.MestoRodjenja.Length > 50)
                    return BadRequest("Nevalidno mesto rođenja!");

                autor.MestoRodjenja = dto.MestoRodjenja;
            }
            else
            {
                autor.MestoRodjenja = null;
            }

            if (dto.Biografija != null)
            {
                if (dto.Biografija.Length > 2000)
                    return BadRequest("Biografija je predugačka!");

                autor.Biografija = dto.Biografija;
            }
            else
            {
                autor.Biografija = null;
            }

            if (dto.DatumRodjenja.HasValue)
            {
                if (dto.DatumRodjenja.Value > DateTime.Now)
                    return BadRequest("Datum rođenja ne može biti u budućnosti!");

                if (autor.DatumSmrti.HasValue && dto.DatumRodjenja.Value >= autor.DatumSmrti.Value)
                    return BadRequest("Datum rođenja ne može biti posle datuma smrti!");


                autor.DatumRodjenja = dto.DatumRodjenja.Value;
            }
            else
            {
                return BadRequest("Unesite datum rođenja!");
            }

           
            if (dto.DatumSmrti.HasValue)
            {
                var datumRodjenjaZaProveru = dto.DatumRodjenja ?? autor.DatumRodjenja;

                if (dto.DatumSmrti.Value <= datumRodjenjaZaProveru)
                    return BadRequest("Datum smrti mora biti posle datuma rođenja!");

                if (dto.DatumSmrti.Value > DateTime.Now)
                    return BadRequest("Datum smrti ne može biti u budućnosti!");

                autor.DatumSmrti = dto.DatumSmrti.Value;
            }
            else
            {
                autor.DatumSmrti = null;
            }

            try
            {
                await Context.SaveChangesAsync();
                return Ok("Autor uspešno ažuriran.");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("IzbrisiAutora/{ime}")]
        [HttpDelete]
        public async Task<ActionResult> IzbrisiAutora(string ime)
        {
            if (string.IsNullOrWhiteSpace(ime) || ime.Length > 100)
            {
                return BadRequest("Pogrešno ime autora!");
            }

            var autor = await Context.Autori
                .Include(a => a.Knjige) 
                .Where(a => a.ImePrezime == ime)
                .FirstOrDefaultAsync();

            if (autor == null)
            {
                return BadRequest("Autor ne postoji!");
            }

            if (autor.Knjige != null && autor.Knjige.Any())
            {
                return BadRequest("Autor ne može biti obrisan jer postoje knjige koje je napisao!");
            }

            try
            {
                Context.Autori.Remove(autor);
                await Context.SaveChangesAsync();
                return Ok("Uspešno izbrisan autor!");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

    }
}