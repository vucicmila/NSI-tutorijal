using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class BibliotekaFooterDTO
    {
   
        public string? Adresa { get; set; }

        public string? Telefon { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? RadnoVreme { get; set; }
    }
}
