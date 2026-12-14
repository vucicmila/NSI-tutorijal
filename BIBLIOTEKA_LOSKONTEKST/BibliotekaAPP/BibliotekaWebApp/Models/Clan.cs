using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Clan
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Range(100, 100000)]
        public int BrojClanskeKarte { get; set; }

        [Required]
        [MaxLength(100)]
        public string? ImePrezime { get; set; }

        [MaxLength(100)]
        public string? Email { get; set; }

        [Required]
        [RegularExpression(@"^\d{9,10}$", ErrorMessage = "Telefon mora imati 9 ili 10 cifara.")]
        public string? Telefon { get; set; }

        [MaxLength(150)]
        public string? Adresa { get; set; }

        [Required]
        public DateTime DatumUclanjenja { get; set; }

        [Required]
        public DateTime ClanarinaVaziDo { get; set; }

        [Required]
        [RegularExpression("^(Da|Ne)$", ErrorMessage = "Dozvoljeno: Da ili Ne")]
        [StringLength(2)]
        public string? BesplatnaClanarina { get; set; }

        public virtual List<Iznajmljivanje>? Iznajmljivanja { get; set; }

        public virtual List<Rezervacija>? Rezervacije { get; set; }
    }

}
