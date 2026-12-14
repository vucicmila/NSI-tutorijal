using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    public class Rezervacija
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime DatumRezervacije { get; set; }

        [Required]
        public int Status { get; set; } = (int)RezervacijaStatus.Aktivna;

        public DateTime? RokZaPreuzimanje { get; set; }

        public DateTime? DatumRealizacije { get; set; }

        public DateTime? DatumOtkazivanja { get; set; }

        [Required]
        [ForeignKey("KnjigaID")]
        public virtual Knjiga? Knjiga { get; set; }

        [Required]
        [ForeignKey("ClanID")]
        public virtual Clan? Clan { get; set; }

        [ForeignKey("PrimerakID")]
        public virtual Primerak? Primerak { get; set; }
    }

    public enum RezervacijaStatus
    {
        Aktivna = 0,
        Spremna = 1,
        Realizovana = 2,
        Otkazana = 3,
        Istekla = 4
    }
}
