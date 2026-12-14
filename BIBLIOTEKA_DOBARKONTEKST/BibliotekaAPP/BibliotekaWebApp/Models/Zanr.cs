using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Zanr
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [MaxLength(50)]
        public string? Naziv { get; set; }

        public virtual List<Knjiga>? Knjige { get; set; }
    }
}