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
    public class KnjigaController : ControllerBase
    {
        public BibliotekaContext Context { get; set; }

        public KnjigaController(BibliotekaContext context)
        {
            Context = context;
        }

        [Route("PreuzmiSveKnjige")]
        [HttpGet]
        public async Task<ActionResult> PreuzmiSveKnjige()
        {
            try
            {
                var knjige = await Context.Knjige
                    .Include(k => k.Zanr)
                    .Include(k => k.Autor)
                    .OrderBy(k => k.Naziv)
                    .Select(k => new
                    {
                        k.ID,
                        k.Naziv,
                        k.ISBN,
                        k.GodinaIzdavanja,
                        k.Opis,
                        k.BrojStrana,
                        k.Jezik,
                        k.Izdavac,
                        Slika = k.SlikaUrl,

                        Zanr = new
                        {
                            k.Zanr!.ID,
                            k.Zanr.Naziv
                        },

                        Autor = new
                        {
                            k.Autor!.ID,
                            k.Autor.ImePrezime
                        },

                    })
                    .ToListAsync();

                return Ok(knjige);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("PreuzmiKnjigu/{isbn}")]
        [HttpGet]
        public async Task<ActionResult> PreuzmiKnjigu(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
            {
                return BadRequest("ISBN nije ispravan!");
            }

            try
            {
                var knjiga = await Context.Knjige
                    .Include(k => k.Zanr)
                    .Include(k => k.Autor)
                    .Where(k => k.ISBN == isbn)
                    .Select(k => new
                    {
                        k.ID,
                        k.Naziv,
                        k.ISBN,
                        k.GodinaIzdavanja,
                        k.Opis,
                        k.BrojStrana,
                        k.Jezik,
                        k.Izdavac,
                        Slika = k.SlikaUrl,

                        Zanr = new
                        {
                            k.Zanr!.ID,
                            k.Zanr.Naziv
                        },

                        Autor = new
                        {
                            k.Autor!.ID,
                            k.Autor.ImePrezime
                        }
                    })
                    .FirstOrDefaultAsync();

                if (knjiga == null)
                {
                    return NotFound("Knjiga sa datim ISBN-om ne postoji!");
                }

                return Ok(knjiga);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("PreuzmiKnjiguSaPrimercima/{isbn}")]
        [HttpGet]
        public async Task<ActionResult> PreuzmiKnjiguSaPrimercima(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
            {
                return BadRequest("ISBN nije ispravan!");
            }

            try
            {
                var knjiga = await Context.Knjige
                    .Include(k => k.Zanr)
                    .Include(k => k.Autor)
                    .Include(k => k.PrimerciKnjige)
                    .Where(k => k.ISBN == isbn)
                    .Select(k => new
                    {
                        k.ID,
                        k.Naziv,
                        k.ISBN,
                        k.GodinaIzdavanja,
                        k.Opis,
                        k.BrojStrana,
                        k.Jezik,
                        k.Izdavac,
                        Slika = k.SlikaUrl,

                        Zanr = new
                        {
                            k.Zanr!.ID,
                            k.Zanr.Naziv
                        },

                        Autor = new
                        {
                            k.Autor!.ID,
                            k.Autor.ImePrezime
                        },

                        Primerci = k.PrimerciKnjige!.Select(p => new
                        {
                            p.ID,
                            p.InventarskiBroj,
                            p.DatumNabavke,
                            Status = (StatusPrimerka)p.Status
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (knjiga == null)
                {
                    return NotFound("Knjiga sa datim ISBN-om ne postoji!");
                }

                return Ok(knjiga);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        // [Route("PreuzmiKnjigePoZanru/{zanr}")]
        // [HttpGet]
        // public async Task<ActionResult> PreuzmiKnjigePoZanru(string zanr)
        // {
        //     if (string.IsNullOrWhiteSpace(zanr))
        //         return BadRequest("Naziv žanra nije ispravan!");

        //     try
        //     {
        //         var knjige = await Context.Knjige
        //             .Include(k => k.Zanr)
        //             .Include(k => k.Autor)
        //             .Where(k => k.Zanr!.Naziv == zanr)
        //             .OrderBy(k => k.Naziv)
        //             .Select(k => new
        //             {
        //                 k.ID,
        //                 k.Naziv,
        //                 k.ISBN,
        //                 k.GodinaIzdavanja,
        //                 k.Opis,
        //                 k.BrojStrana,
        //                 k.Jezik,
        //                 k.Izdavac,
        //                 Slika = k.SlikaUrl,

        //                 Zanr = new
        //                 {
        //                     k.Zanr!.ID,
        //                     k.Zanr.Naziv
        //                 },

        //                 Autor = new
        //                 {
        //                     k.Autor!.ID,
        //                     k.Autor.ImePrezime
        //                 },

        //             })
        //             .ToListAsync();

        //         if (knjige.Count == 0)
        //             return Ok("Nema knjiga za dati žanr!");

        //         return Ok(knjige);
        //     }
        //     catch (Exception e)
        //     {
        //         return BadRequest(e.Message);
        //     }
        // }

        // [Route("PreuzmiKnjigePoAutoru/{imePrezime}")]
        // [HttpGet]
        // public async Task<ActionResult> PreuzmiKnjigePoAutoru(string imePrezime)
        // {
        //     if (string.IsNullOrWhiteSpace(imePrezime))
        //         return BadRequest("Ime autora nije ispravno!");

        //     try
        //     {
        //         var knjige = await Context.Knjige
        //             .Include(k => k.Autor)
        //             .Include(k => k.Zanr)
        //             .Where(k => k.Autor != null && 
        //                 k.Autor.ImePrezime != null &&
        //                 k.Autor.ImePrezime.ToLower().Contains(imePrezime.ToLower()))
        //             .OrderBy(k => k.Naziv)
        //             .Select(k => new
        //             {
        //                 k.ID,
        //                 k.Naziv,
        //                 k.ISBN,
        //                 k.GodinaIzdavanja,
        //                 k.Opis,
        //                 k.BrojStrana,
        //                 k.Jezik,
        //                 k.Izdavac,
        //                 Slika = k.SlikaUrl,

        //                 Zanr = new
        //                 {
        //                     k.Zanr!.ID,
        //                     k.Zanr.Naziv
        //                 },

        //                 Autor = new
        //                 {
        //                     k.Autor!.ID,
        //                     k.Autor.ImePrezime
        //                 },

        //             })
        //             .ToListAsync();

        //         if (knjige.Count == 0)
        //             return Ok("Nema knjiga za datog autora.");

        //         return Ok(knjige);
        //     }
        //     catch (Exception e)
        //     {
        //         return BadRequest(e.Message);
        //     }
        // }

        [Route("PreuzmiKnjigePoNazivu/{naziv}")]
        [HttpGet]
        public async Task<ActionResult> PreuzmiKnjigePoNazivu(string naziv)
        {
            if (string.IsNullOrWhiteSpace(naziv))
                return BadRequest("Naziv knjige nije ispravan!");

            try
            {
                var knjige = await Context.Knjige
                    .Include(k => k.Autor)
                    .Include(k => k.Zanr)
                    .Where(k => k.Naziv != null &&
                                k.Naziv.ToLower().Contains(naziv.ToLower()))
                    .OrderBy(k => k.Naziv)
                    .Select(k => new
                    {
                        k.ID,
                        k.Naziv,
                        k.ISBN,
                        k.GodinaIzdavanja,
                        k.Opis,
                        k.BrojStrana,
                        k.Jezik,
                        k.Izdavac,
                        Slika = k.SlikaUrl,

                        Zanr = new
                        {
                            k.Zanr!.ID,
                            k.Zanr.Naziv
                        },

                        Autor = new
                        {
                            k.Autor!.ID,
                            k.Autor.ImePrezime
                        },

                    })
                    .ToListAsync();

                if (knjige.Count == 0)
                    return Ok("Nijedna knjiga sa tim nazivom nije pronađena.");

                return Ok(knjige);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("PreuzmiKnjigePoNazivuSaPrimercima/{naziv}")]
        [HttpGet]
        public async Task<ActionResult> PreuzmiKnjigePoNazivuSaPrimercima(string naziv)
        {
            if (string.IsNullOrWhiteSpace(naziv))
                return BadRequest("Naziv knjige nije ispravan!");

            try
            {
                var knjige = await Context.Knjige
                    .Include(k => k.Autor)
                    .Include(k => k.Zanr)
                    .Include(k => k.PrimerciKnjige)
                    .Where(k => k.Naziv != null &&
                                k.Naziv.ToLower().Contains(naziv.ToLower()))
                    .OrderBy(k => k.Naziv)
                    .Select(k => new
                    {
                        k.ID,
                        k.Naziv,
                        k.ISBN,
                        k.GodinaIzdavanja,
                        k.Opis,
                        k.BrojStrana,
                        k.Jezik,
                        k.Izdavac,
                        Slika = k.SlikaUrl,

                        Zanr = new
                        {
                            k.Zanr!.ID,
                            k.Zanr.Naziv
                        },

                        Autor = new
                        {
                            k.Autor!.ID,
                            k.Autor.ImePrezime
                        },

                        Primerci = k.PrimerciKnjige!.Select(p => new
                        {
                            p.ID,
                            p.InventarskiBroj,
                            p.DatumNabavke,
                            Status = (StatusPrimerka)p.Status
                        }).ToList()
                    })
                    .ToListAsync();

                if (knjige.Count == 0)
                    return Ok("Nijedna knjiga sa tim nazivom nije pronađena.");

                return Ok(knjige);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        
        [Route("PreuzmiDostupneKnjige")]
        [HttpGet]
        public async Task<ActionResult> PreuzmiDostupneKnjige()
        {
            try
            {
                var knjige = await Context.Knjige
                    .Include(k => k.Zanr)
                    .Include(k => k.Autor)
                    .Include(k => k.PrimerciKnjige)
                    .Where(k => k.PrimerciKnjige != null && k.PrimerciKnjige!.Any(p => p.Status == (int)StatusPrimerka.Dostupno))
                    .OrderBy(k => k.Naziv)
                    .Select(k => new
                    {
                        k.ID,
                        k.Naziv,
                        k.ISBN,
                        k.GodinaIzdavanja,
                        k.Opis,
                        k.BrojStrana,
                        k.Jezik,
                        k.Izdavac,
                        Slika = k.SlikaUrl,

                        Zanr = new
                        {
                            k.Zanr!.ID,
                            k.Zanr.Naziv
                        },

                        Autor = new
                        {
                            k.Autor!.ID,
                            k.Autor.ImePrezime
                        },


                        Primerci = k.PrimerciKnjige!
                            .Where(p => p.Status == (int)StatusPrimerka.Dostupno)
                            .Select(p => new
                            {
                                p.ID,
                                p.InventarskiBroj,
                                Status = p.Status.ToString()
                            })
                    })
                    .ToListAsync();

                if (knjige.Count == 0)
                    return Ok("Trenutno nema dostupnih knjiga.");

                return Ok(knjige);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("PretraziKnjige")]
        [HttpPost]
        public async Task<ActionResult> PretraziKnjige([FromBody] PretragaKnjigaDTO dto)
        {
            try
            {
                var query = Context.Knjige
                    .Include(k => k.Autor)
                    .Include(k => k.Zanr)
                    .Include(k => k.PrimerciKnjige)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(dto.Naziv))
                    query = query.Where(k => k.Naziv != null && k.Naziv.ToLower().Contains(dto.Naziv.ToLower()));

                if (!string.IsNullOrWhiteSpace(dto.Zanr))
                    query = query.Where(k => k.Zanr != null && k.Zanr.Naziv!.ToLower().Equals(dto.Zanr.ToLower()));

                if (!string.IsNullOrWhiteSpace(dto.Autor))
                    query = query.Where(k => k.Autor != null && k.Autor.ImePrezime!.ToLower().Contains(dto.Autor.ToLower()));

                if (dto.Dostupno.HasValue && dto.Dostupno.Value)
                    query = query.Where(k => k.PrimerciKnjige != null && k.PrimerciKnjige.Any(p => p.Status == (int)StatusPrimerka.Dostupno));

                var knjige = await query.OrderBy(k => k.Naziv).Select(k => new
                {
                    k.ID,
                    k.Naziv,
                    k.ISBN,
                    k.GodinaIzdavanja,
                    k.Opis,
                    k.BrojStrana,
                    k.Jezik,
                    k.Izdavac,
                    Slika = k.SlikaUrl,

                    Zanr = k.Zanr != null ? new { k.Zanr.ID, k.Zanr.Naziv } : null,
                    Autor = k.Autor != null ? new { k.Autor.ID, k.Autor.ImePrezime } : null,
                    Primerci = k.PrimerciKnjige != null
                                ? k.PrimerciKnjige.Select(p => new { p.ID, p.InventarskiBroj, Status = p.Status.ToString() })
                                : null
                }).ToListAsync();

                if (knjige.Count == 0)
                    return BadRequest("Trenutno nema dostupnih knjiga.");

                return Ok(knjige); 

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("BrojDostupnihPrimeraka/{isbn}")]
        [HttpGet]
        public async Task<ActionResult> BrojDostupnihPrimeraka(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return BadRequest("ISBN nije ispravan!");

            try
            {
                var knjiga = await Context.Knjige
                    .Include(k => k.PrimerciKnjige)
                    .FirstOrDefaultAsync(k => k.ISBN == isbn);

                if (knjiga == null)
                    return NotFound("Knjiga sa datim ISBN-om ne postoji!");

                var brojDostupnih = knjiga.PrimerciKnjige?
                    .Count(p => p.Status == (int)StatusPrimerka.Dostupno) ?? 0;

                return Ok(new 
                { 
                    BrojDostupnihPrimeraka = brojDostupnih
                });
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        
        [HttpPost("DodajKnjigu")]
        public async Task<ActionResult> DodajKnjigu([FromBody] DodavanjeKnjigaDTO dto)
        {
            if (dto == null)
                return BadRequest("Podaci o knjizi nisu poslati!");

            if (string.IsNullOrWhiteSpace(dto.Naziv))
                return BadRequest("Naziv knjige je obavezan!");

            if (string.IsNullOrWhiteSpace(dto.ISBN))
                return BadRequest("ISBN je obavezan!");

            if (!dto.GodinaIzdavanja.HasValue)
                return BadRequest("Godina izdavanja je obavezna!");

            if (string.IsNullOrWhiteSpace(dto.Jezik))
                return BadRequest("Jezik je obavezan!");

            if (string.IsNullOrWhiteSpace(dto.ZanrNaziv))
                return BadRequest("Žanr je obavezan!");

            if (string.IsNullOrWhiteSpace(dto.AutorIme))
                return BadRequest("Autor je obavezan!");

            if (dto.Naziv.Length > 150)
                return BadRequest("Naziv knjige ne sme biti duži od 150 karaktera!");

            if (!(dto.ISBN.Length == 10 || dto.ISBN.Length == 13) || !dto.ISBN.All(char.IsDigit))
                return BadRequest("ISBN mora imati 10 ili 13 cifara!");

            var isbnPostoji = await Context.Knjige.AnyAsync(k => k.ISBN == dto.ISBN);
            if (isbnPostoji)
                return BadRequest("Knjiga sa ovim ISBN-om već postoji!");

            if (dto.GodinaIzdavanja < 1 || dto.GodinaIzdavanja > DateTime.Now.Year)
                return BadRequest("Godina izdavanja nije validna!");

            if (dto.BrojStrana.HasValue)
            {
                if (dto.BrojStrana <= 0 || dto.BrojStrana > 10000)
                    return BadRequest("Broj strana mora biti između 1 i 10 000!");
            }

            if (!string.IsNullOrWhiteSpace(dto.SlikaUrl))
            {
                if (dto.SlikaUrl.Length > 255)
                    return BadRequest("URL slike je predugačak!");

                if (!System.IO.File.Exists(dto.SlikaUrl))
                    return BadRequest("Fajl na datoj putanji slike ne postoji!");
            }

            if (dto.Jezik.Length > 50)
                return BadRequest("Jezik ne sme biti duži od 50 karaktera!");

            if (!string.IsNullOrWhiteSpace(dto.Izdavac) && dto.Izdavac.Length > 100)
                return BadRequest("Naziv izdavača ne sme biti duži od 100 karaktera!");

            if (!string.IsNullOrWhiteSpace(dto.Opis) && dto.Opis.Length > 1000)
                return BadRequest("Opis ne sme biti duži od 1000 karaktera!");

            var zanr = await Context.Zanrovi
                .FirstOrDefaultAsync(z => z.Naziv == dto.ZanrNaziv);

            if (zanr == null)
                return BadRequest($"Žanr '{dto.ZanrNaziv}' ne postoji!");

            var autor = await Context.Autori
                .FirstOrDefaultAsync(a => a.ImePrezime == dto.AutorIme);

            if (autor == null)
                return BadRequest($"Autor '{dto.AutorIme}' ne postoji!");

            var knjiga = new Knjiga
            {
                Naziv = dto.Naziv,
                ISBN = dto.ISBN,
                SlikaUrl = dto.SlikaUrl,
                GodinaIzdavanja = dto.GodinaIzdavanja.Value,
                Opis = dto.Opis,
                BrojStrana = dto.BrojStrana,
                Jezik = dto.Jezik,
                Izdavac = dto.Izdavac,
                Zanr = zanr,
                Autor = autor
            };

            try
            {
                Context.Knjige.Add(knjiga);
                await Context.SaveChangesAsync();

                return Ok(new
                {
                    Poruka = "Knjiga je uspešno dodata!",
                    KnjigaID = knjiga.ID,
                    ISBN = knjiga.ISBN
                });
            }
            catch (Exception e)
            {
                return BadRequest($"Greška prilikom dodavanja knjige: {e.Message}");
            }
        }


        [Route("PromeniKnjigu/{stariIsbn}")]
        [HttpPut]
        public async Task<ActionResult> PromeniKnjigu(string stariIsbn, [FromBody] KnjigaDTO dto)
        {
  

            if (string.IsNullOrWhiteSpace(stariIsbn))
                return BadRequest("ISBN nije ispravan!");

            var knjiga = await Context.Knjige
                .FirstOrDefaultAsync(k => k.ISBN == stariIsbn);

            if (knjiga == null)
                return NotFound("Knjiga sa datim ISBN-om ne postoji!");

            var stariISBN = knjiga.ISBN;
            var staraSlikaUrl = knjiga.SlikaUrl;

            if (dto == null)
                return BadRequest("Podaci o knjizi nisu poslati!");

            if (!string.IsNullOrWhiteSpace(dto.Naziv))
            {
                if (dto.Naziv.Length > 150)
                    return BadRequest("Neispravan naziv knjige!");
                knjiga.Naziv = dto.Naziv;
            }
            else
            {
                return BadRequest("Unesite naziv knjige!");
            }

            bool promenjenISBN = false;

            if (!string.IsNullOrWhiteSpace(dto.ISBN))
            {
                if (!(dto.ISBN.Length == 10 || dto.ISBN.Length == 13) || !dto.ISBN.All(char.IsDigit))
                    return BadRequest("Neispravan ISBN! Mora imati 10 ili 13 cifara.");

                var isbnPostoji = await Context.Knjige.AnyAsync(k => k.ISBN == dto.ISBN && k.ID != knjiga.ID);
                if (isbnPostoji)
                    return BadRequest("Knjiga sa ovim ISBN-om već postoji!");

                if (knjiga.ISBN != dto.ISBN)
                {
                    promenjenISBN = true;
                    knjiga.ISBN = dto.ISBN;

                    if (!string.IsNullOrWhiteSpace(knjiga.SlikaUrl))
                    {
                        var ext = Path.GetExtension(knjiga.SlikaUrl);
                        knjiga.SlikaUrl = $"/images/knjige/{dto.ISBN}{ext}";
                    }
                }

            }
            else
            {
                return BadRequest("Unesite ISBN knjige!");
            }

            if (!string.IsNullOrWhiteSpace(dto.SlikaUrl))
            {
                if (dto.SlikaUrl.Length > 255)
                    return BadRequest("Neispravan URL!");
                if (!System.IO.File.Exists(dto.SlikaUrl))
                    return BadRequest("Fajl na datom URL-u ne postoji!");
                knjiga.SlikaUrl = dto.SlikaUrl;
            }

            if (dto.GodinaIzdavanja.HasValue)
            {
                if (dto.GodinaIzdavanja < 1 || dto.GodinaIzdavanja > DateTime.Now.Year)
                    return BadRequest("Godina izdavanja nije validna!");
                knjiga.GodinaIzdavanja = dto.GodinaIzdavanja.Value;
            }
            else
            {
                return BadRequest("Unesite godinu izdavanja knjige!");
            }

            if (dto.BrojStrana.HasValue)
            {
                if (dto.BrojStrana <= 0)
                    return BadRequest("Broj strana mora biti veći od 0!");

                if (dto.BrojStrana > 10000)
                    return BadRequest("Broj strana mora biti manji od 10 000!");

                knjiga.BrojStrana = dto.BrojStrana.Value;
            }
            else
            {
                knjiga.BrojStrana = null;
            }

            if (!string.IsNullOrWhiteSpace(dto.Jezik))
            {
                if (dto.Jezik.Length > 50)
                    return BadRequest("Neispravan jezik!");
                knjiga.Jezik = dto.Jezik;
            }
            else
            {
                return BadRequest("Unesite jezik na kome je knjiga napisana!");
            }

            if (!string.IsNullOrWhiteSpace(dto.Izdavac))
            {
                if (dto.Izdavac.Length > 100)
                    return BadRequest("Neispravan naziv izdavača!");
                knjiga.Izdavac = dto.Izdavac;
            }
            else
            {
                knjiga.Izdavac = null;
            }

            if (!string.IsNullOrWhiteSpace(dto.Opis))
            {
                if (dto.Opis.Length > 1000)
                    return BadRequest("Opis ne sme biti duži od 1000 karaktera!");
                knjiga.Opis = dto.Opis;
            }
            else
            {
                knjiga.Opis = null;
            }


            if (!string.IsNullOrWhiteSpace(dto.ZanrNaziv))
            {
                var zanr = await Context.Zanrovi.FirstOrDefaultAsync(z => z.Naziv == dto.ZanrNaziv);
                if (zanr == null)
                    return BadRequest($"Žanr '{dto.ZanrNaziv}' ne postoji!");
                knjiga.Zanr = zanr;
            }
                    else
            {
                return BadRequest("Unesite naziv žanra knjige!");
            }

            if (!string.IsNullOrWhiteSpace(dto.AutorIme))
            {
                var autor = await Context.Autori.FirstOrDefaultAsync(a => a.ImePrezime == dto.AutorIme);
                if (autor == null)
                    return BadRequest($"Autor '{dto.AutorIme}' ne postoji!");
                knjiga.Autor = autor;
            }
                    else
            {
                return BadRequest("Unesite ime autora knjige!");
            }

            try
            {
                await Context.SaveChangesAsync();

                if (promenjenISBN && !string.IsNullOrWhiteSpace(staraSlikaUrl))
                {
                    var root = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

                    var staraPutanja = Path.Combine(
                        root,
                        staraSlikaUrl.TrimStart('/')
                    );

                    var novaPutanja = Path.Combine(
                        root,
                        knjiga.SlikaUrl!.TrimStart('/')
                    );

                    if (System.IO.File.Exists(staraPutanja))
                    {
                        System.IO.File.Move(staraPutanja, novaPutanja);
                    }
                }

                return Ok("Knjiga uspešno ažurirana!");
            }
            catch (Exception e)
            {
                return BadRequest($"Greška prilikom ažuriranja knjige: {e.Message}");
            }
        }

        [HttpPut("PromeniSliku/{id}")]
        public async Task<ActionResult> PromeniSliku(int id, IFormFile slika)
        {

            var knjiga = await Context.Knjige.FindAsync(id);

            if (knjiga == null)
                return NotFound("Knjiga ne postoji!");

            if (slika == null || slika.Length == 0)
                return BadRequest("Slika nije poslata!");

            var dozvoljeneEkstenzije = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var ext = Path.GetExtension(slika.FileName).ToLower();

            if (!dozvoljeneEkstenzije.Contains(ext))
                return BadRequest("Nedozvoljen format slike!");

            var folder = Path.Combine("wwwroot", "images", "knjige");
            Directory.CreateDirectory(folder);

            var fileName = $"{knjiga.ISBN}{ext}";
            var path = Path.Combine(folder, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await slika.CopyToAsync(stream);
            }

            knjiga.SlikaUrl = $"/images/knjige/{fileName}";

            await Context.SaveChangesAsync();

            var postojeceSlike = Directory.GetFiles(folder, $"{knjiga.ISBN}.*");

            foreach (var file in postojeceSlike)
            {
                var ext1 = Path.GetExtension(file).ToLower();
                if(!ext1.Equals(ext))
                    System.IO.File.Delete(file);
            }

            return Ok(new { slika = knjiga.SlikaUrl });
        }



        [Route("IzbrisiKnjigu/{isbn}")]
        [HttpDelete]
        public async Task<ActionResult> IzbrisiKnjigu(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return BadRequest("ISBN nije ispravan!");

            var knjiga = await Context.Knjige
                .FirstOrDefaultAsync(k => k.ISBN == isbn);

            if (knjiga == null)
                return NotFound("Knjiga sa datim ISBN-om ne postoji!");

            bool imaPrimerke = await Context.Primerci
                .AnyAsync(p => p.Knjiga != null && p.Knjiga.ID == knjiga.ID);

            if (imaPrimerke)
                return BadRequest("Knjiga ne može biti obrisana jer postoje primerci u biblioteci!");

            bool imaAktivneRezervacije = await Context.Rezervacije
                .AnyAsync(r => r.Knjiga!.ID == knjiga.ID &&
                               (r.Status == (int)RezervacijaStatus.Aktivna ||
                                r.Status == (int)RezervacijaStatus.Spremna));

            if (imaAktivneRezervacije)
                return BadRequest("Knjiga ne može biti obrisana jer ima aktivne rezervacije!");

            var slikaUrl = knjiga.SlikaUrl;
            try
            {
                var zavrseneRezervacije = await Context.Rezervacije
                    .Where(r => r.Knjiga!.ID == knjiga.ID)
                    .ToListAsync();

                if (zavrseneRezervacije.Count > 0)
                {
                    Context.Rezervacije.RemoveRange(zavrseneRezervacije);
                }

                Context.Knjige.Remove(knjiga);
                await Context.SaveChangesAsync();

                if (!string.IsNullOrWhiteSpace(slikaUrl))
                {
                    var punaPutanja = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        slikaUrl.TrimStart('/')
                    );

                    if (System.IO.File.Exists(punaPutanja))
                    {
                        System.IO.File.Delete(punaPutanja);
                    }
                }
                return Ok($"Knjiga sa ISBN-om {isbn} je uspešno obrisana.");
            }
            catch (Exception e)
            {
                return BadRequest($"Greška prilikom brisanja knjige: {e.Message}");
            }
        }














    }
}