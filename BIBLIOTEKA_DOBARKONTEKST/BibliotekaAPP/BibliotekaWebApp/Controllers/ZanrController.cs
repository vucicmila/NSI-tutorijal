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
    public class ZanrController : ControllerBase
    {
        public BibliotekaContext Context { get; set; }

        public ZanrController(BibliotekaContext context)
        {
            Context = context;
        }

        [Route("PreuzmiZanrove")]
        [HttpGet]
        public async Task<ActionResult> PreuzmiZanrove()
        {
            try
            {
                return Ok(await Context.Zanrovi
                    .OrderBy(p => p.Naziv)
                    .Select(p => new {
                        Id = p.ID,
                        Naziv = p.Naziv
                    })
                    .ToListAsync());
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("PreuzmiZanrPoNazivu/{naziv}")]
        [HttpGet]
        public async Task<ActionResult> PreuzmiZanrPoNazivu(string naziv)
        {
            if (string.IsNullOrWhiteSpace(naziv) || naziv.Length > 50)
            {
                return BadRequest("Pogrešan naziv!");
            }
            try
            {
                var rezultat = await Context.Zanrovi
                        .Where(a => a.Naziv!.Contains(naziv)) 
                        .Select(a => new
                        {
                            Id = a.ID,
                            Naziv = a.Naziv
                        })
                        .ToListAsync();

                if (rezultat.Count == 0)
                {
                    return Ok("Nema žanrova za uneti naziv.");
                }
                
                return Ok(rezultat);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [Route("DodajZanr")]
        [HttpPost]
        public async Task<ActionResult> DodajZanr([FromBody] DodavanjeZanraDTO dto)
        {
            var zanrvracen = Context.Zanrovi.Where(p => p.Naziv == dto.Naziv).FirstOrDefault();

            if (zanrvracen != null)
            {
                return BadRequest("Žanr već postoji!");
            }

            if (string.IsNullOrWhiteSpace(dto.Naziv) || dto.Naziv.Length > 50)
            {
                return BadRequest("Nevalidan naziv!");
            }

            var zanr = new Zanr
            {
                Naziv = dto.Naziv
            };

            try
            {
                Context.Zanrovi.Add(zanr);
                await Context.SaveChangesAsync();
                return Ok($"Žanr je dodat! ID je: {zanr.ID}");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("PromeniZanr")]
        [HttpPut]
        public async Task<ActionResult> PromeniZanr([FromBody] ZanrDTO dto)
        {
            var zanrvracen = Context.Zanrovi.Where(p => p.Naziv == dto.NoviNaziv).FirstOrDefault();

            if (zanrvracen != null)
            {
                return BadRequest("Uneti naziv žanra već postoji!");
            }

            if (string.IsNullOrWhiteSpace(dto.StariNaziv) || dto.StariNaziv.Length > 50)
            {
                return BadRequest("Nevalidan naziv!");
            }
            

            if (string.IsNullOrWhiteSpace(dto.NoviNaziv) || dto.NoviNaziv.Length > 50)
            {
                return BadRequest("Nevalidan naziv!");
            }
            try
            {
                var zanr = Context.Zanrovi.Where(p => p.Naziv == dto.StariNaziv).FirstOrDefault();

                if (zanr != null)
                {
                    zanr.Naziv = dto.NoviNaziv;
                    
                    await Context.SaveChangesAsync();
                    return Ok(zanr);
                }
                else
                {
                    return BadRequest("Žanr nije pronađen!");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("IzbrisiZanr/{naziv}")]
        [HttpDelete]
        public async Task<ActionResult> IzbrisiZanr(string naziv)
        {
            
            if (string.IsNullOrWhiteSpace(naziv) || naziv.Length > 50)
            {
                return BadRequest("Pogrešan naziv!");
            }

            var zanr = await Context.Zanrovi
                .Include(z => z.Knjige) 
                .Where(z => z.Naziv == naziv)
                .FirstOrDefaultAsync();

            if (zanr == null)
            {
                return BadRequest("Žanr ne postoji!");
            }

            if (zanr.Knjige != null && zanr.Knjige.Any())
            {
                return BadRequest("Žanr ne može biti obrisan jer postoje knjige koje pripadaju ovom žanru!");
            }

            try
            {
                Context.Zanrovi.Remove(zanr);
                await Context.SaveChangesAsync();
                return Ok("Uspešno izbrisan žanr!");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

    }
}