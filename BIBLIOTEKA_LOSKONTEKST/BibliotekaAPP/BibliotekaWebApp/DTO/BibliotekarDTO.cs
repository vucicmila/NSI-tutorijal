using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class BibliotekarDTO
    {
        public string? ImePrezime { get; set; }
        public string? JMBG { get; set; }
        public DateTime? DatumRodjenja { get; set; }
        public string? Pol { get; set; }
        public string? Grad { get; set; }
        public string? Adresa { get; set; }
        public DateTime? DatumZaposljenja { get; set; }
        public int? Plata { get; set; }
        public string? TrenutnoZaposljen { get; set; }
        public string? Telefon { get; set; }

        public string? Email { get; set; }
        public string? Lozinka { get; set; }

    }
}
