using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Bibliotekar
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [Range(1000,9999)]
        public int? JBR { get; set; }

        [Required]
        [MaxLength(100)]
        public string? ImePrezime { get; set; }

        [Required]
        [RegularExpression(@"\d+")]
        [StringLength(13)]
        public string? JMBG { get; set; }

        [Required]
        public DateTime DatumRodjenja { get; set; }

        [Required]
        [RegularExpression("^[MŽ]$", ErrorMessage = "Pol mora biti M ili Ž")]
        [StringLength(1)]
        public string? Pol { get; set; }

        [Required]
        [MaxLength(50)]
        public string? Grad { get; set; }    

        [Required]
        [MaxLength(100)]
        public string? Adresa { get; set; }    

        [Required]
        public DateTime DatumZaposljenja { get; set; }

        [Required]
        [RegularExpression("^(Da|Ne)$", ErrorMessage = "Dozvoljeno: Da ili Ne")]
        [StringLength(2)]
        public string? TrenutnoZaposljen { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Plata { get; set; }

        [Required]
        [RegularExpression(@"^\d{9,10}$", ErrorMessage = "Telefon mora imati 9 ili 10 cifara.")]
        public string? Telefon { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public string? Lozinka { get; set; }

    }

}