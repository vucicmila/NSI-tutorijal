using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    public class Iznajmljivanje
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime DatumIznajmljivanja { get; set; }

        public DateTime? DatumVracanja { get; set; }

        [Required]
        public DateTime RokZaVracanje { get; set; }

        [Required]
        [ForeignKey("PrimerakID")]
        public virtual Primerak? Primerak { get; set; }

        [Required]
        [ForeignKey("ClanID")]
        public virtual Clan? Clan { get; set; }
    }
}
