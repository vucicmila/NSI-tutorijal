using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;

namespace BibliotekaWebApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BibliotekaInfoController : ControllerBase
    {
        public BibliotekaContext Context { get; set; }

        public BibliotekaInfoController(BibliotekaContext context)
        {
            Context = context;
        }

        [Route("PreuzmiInfo")]
        [HttpGet]
        public async Task<ActionResult> PreuzmiInfo()
        {
            try
            {
                var info = await Context.BibliotekaInformacije.FirstOrDefaultAsync();

                if (info == null)
                     return NotFound("Info o biblioteci nije pronađen");


                return Ok(info);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Route("IzmeniFooterInfo")]
        [HttpPut]
        public async Task<ActionResult> IzmeniFooterInfo([FromBody] BibliotekaFooterDTO dto)
        {
            try
            {
                var info = await Context.BibliotekaInformacije.FirstOrDefaultAsync();

                if (info == null)
                    return NotFound("Info o biblioteci nije pronađen");

                if (!string.IsNullOrWhiteSpace(dto.Adresa))
                    info.Adresa = dto.Adresa;

                if (!string.IsNullOrWhiteSpace(dto.Telefon))
                    info.Telefon = dto.Telefon;

                if (!string.IsNullOrWhiteSpace(dto.Email))
                    info.Email = dto.Email;

                if (!string.IsNullOrWhiteSpace(dto.RadnoVreme))
                    info.RadnoVreme = dto.RadnoVreme;

                await Context.SaveChangesAsync();

                return Ok(info);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [Route("IzmeniOsnovniInfo")]
        [HttpPut]
        public async Task<ActionResult> IzmeniOsnovniInfo(
            [FromForm] BibliotekaOsnovniDTO dto)
        {
            try
            {
                var info = await Context.BibliotekaInformacije.FirstOrDefaultAsync();

                if (info == null)
                    return NotFound("Info o biblioteci nije pronađen");

                if (!string.IsNullOrWhiteSpace(dto.Naziv))
                    info.Naziv = dto.Naziv;

                if (!string.IsNullOrWhiteSpace(dto.Opis))
                    info.Opis = dto.Opis;

                string? newFilePath = null;

                if (dto.Slika != null)
                {
                    var extension = Path.GetExtension(dto.Slika.FileName);
                    var fileName = $"pocetna{extension}";

                    var folderPath = Path.Combine("wwwroot", "images", "bibliotekainfo");
                    Directory.CreateDirectory(folderPath);

                    newFilePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(newFilePath, FileMode.Create))
                    {
                        await dto.Slika.CopyToAsync(stream);
                    }

                    info.SlikaUrl = $"/images/bibliotekainfo/{fileName}";
                }

                await Context.SaveChangesAsync();

                if (newFilePath != null)
                {
                    var folderPath = Path.GetDirectoryName(newFilePath)!;

                    foreach (var file in Directory.GetFiles(folderPath))
                    {
                        if (!file.Equals(newFilePath, StringComparison.OrdinalIgnoreCase))
                        {
                            System.IO.File.Delete(file);
                        }
                    }
                }

                return Ok(info);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}