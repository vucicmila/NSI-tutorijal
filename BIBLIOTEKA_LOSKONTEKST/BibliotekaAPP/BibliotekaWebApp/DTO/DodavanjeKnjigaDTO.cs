using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class DodavanjeKnjigaDTO
    {
        public string? Naziv { get; set; }
        public string? ISBN { get; set; }
        public string? SlikaUrl { get; set; }
        public int? GodinaIzdavanja { get; set; }
        public string? Opis { get; set; }
        public int? BrojStrana { get; set; }
        public string? Jezik { get; set; }
        public string? Izdavac { get; set; }
        public string? ZanrNaziv { get; set; }
        public string? AutorIme { get; set; }
    }
}
