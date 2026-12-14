using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    public class Knjiga
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [MaxLength(150)]
        public string? Naziv { get; set; }

        [Required]
        [RegularExpression(@"^\d{10}(\d{3})?$", ErrorMessage = "ISBN mora imati 10 ili 13 cifara.")]
        public string? ISBN { get; set; }

        [MaxLength(255)]
        public string? SlikaUrl { get; set; }

        [Required]
        [Range(1, 2100)]
        public int GodinaIzdavanja { get; set; }

        [MaxLength(1000)]
        public string? Opis { get; set; }

        [Range(1, 10000)]
        public int? BrojStrana { get; set; }

        [Required]
        [MaxLength(50)]
        public string? Jezik { get; set; }

        [MaxLength(100)]
        public string? Izdavac { get; set; }

        [Required]
        [ForeignKey("ZanrID")]
        public virtual Zanr? Zanr { get; set; }

        [Required]
        [ForeignKey("AutorID")]
        public virtual Autor? Autor { get; set; }

        public virtual List<Primerak>? PrimerciKnjige { get; set; }

        public virtual List<Rezervacija>? Rezervacije { get; set; }


    }
}
