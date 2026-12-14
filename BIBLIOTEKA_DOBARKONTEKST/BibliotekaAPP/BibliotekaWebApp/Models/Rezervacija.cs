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

        public DateTime? DatumSpremnosti { get; set; }

        public DateTime? RokZaPreuzimanje { get; set; }

        public DateTime? DatumRealizacije { get; set; }

        public DateTime? DatumIsteka { get; set; }

        [Required]
        public StatusRezervacije Status { get; set; }

        [Required]
        public int ClanID { get; set; }

        [ForeignKey(nameof(ClanID))]
        public virtual Clan? Clan { get; set; }

        [Required]
        public int KnjigaID { get; set; }

        [ForeignKey(nameof(KnjigaID))]
        public virtual Knjiga? Knjiga { get; set; }

        public int? PrimerakID { get; set; }

        [ForeignKey(nameof(PrimerakID))]
        public virtual Primerak? Primerak { get; set; }

        public int? IznajmljivanjeID { get; set; }

        [ForeignKey(nameof(IznajmljivanjeID))]
        public virtual Iznajmljivanje? Iznajmljivanje { get; set; }
    }

    public enum StatusRezervacije
    {
        NaCekanju = 0,
        SpremnaZaPreuzimanje = 1,
        Realizovana = 2,
        Istekla = 3
    }
}
