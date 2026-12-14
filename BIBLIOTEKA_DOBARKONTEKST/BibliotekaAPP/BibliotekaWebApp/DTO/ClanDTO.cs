using System;

namespace DTO
{
    public class ClanDTO
    {
        public string? ImePrezime { get; set; }
        public string? Email { get; set; }
        public string? Telefon { get; set; }
        public string? Adresa { get; set; }
        public DateTime? DatumUclanjenja { get; set; }
        public DateTime? ClanarinaVaziDo { get; set; }
        public string? BesplatnaClanarina { get; set; }
    }
}
