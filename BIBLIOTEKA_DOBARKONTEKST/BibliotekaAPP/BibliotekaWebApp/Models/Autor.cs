using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Autor
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [MaxLength(100)]
        public string? ImePrezime { get; set; }

        [Required]
        public DateTime DatumRodjenja { get; set; }

        public DateTime? DatumSmrti { get; set; }

        [Required]
        [MaxLength(50)]
        public string? DrzavaRodjenja { get; set; }

        [MaxLength(50)]
        public string? MestoRodjenja { get; set; }

        [MaxLength(2000)]
        public string? Biografija { get; set; }

        public virtual List<Knjiga>? Knjige { get; set; }
    }
}
