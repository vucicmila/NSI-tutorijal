using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class BibliotekaInfo
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string? Naziv { get; set; }

        [Required]
        public string? Adresa { get; set; }    
        
        [Required]
        public string? Telefon { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public string? RadnoVreme { get; set; }

        [Required]
        public string? Opis { get; set; }

        [Required]
        public string? SlikaUrl { get; set; }




    }
}
