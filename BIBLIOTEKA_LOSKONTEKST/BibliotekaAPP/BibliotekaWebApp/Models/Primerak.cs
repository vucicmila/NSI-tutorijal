using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    public class Primerak
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [MaxLength(30)]
        public string? InventarskiBroj { get; set; }

        [Required]
        public DateTime DatumNabavke { get; set; }

        [Required]
        public int Status { get; set; }

        [ForeignKey("KnjigaID")]
        public virtual Knjiga? Knjiga { get; set; }

        public virtual List<Iznajmljivanje>? Iznajmljivanja { get; set; }

        public virtual List<Rezervacija>? Rezervacije { get; set; }
    }

    public enum StatusPrimerka
    {
        Dostupno = 0,
        Iznajmljeno = 1,
        Restauracija = 2,
        Rezervisano = 3
    }

}
