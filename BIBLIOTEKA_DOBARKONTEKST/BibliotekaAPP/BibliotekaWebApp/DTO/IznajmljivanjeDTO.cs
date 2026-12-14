using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class IznajmljivanjeDTO
    {
        public bool? ProduziRok { get; set; } = false;

        public DateTime? DatumIznajmljivanja { get; set; }

        public DateTime? DatumVracanja { get; set; }

        public string? PrimerakInventarskiBroj { get; set; }
  
        public  int? ClanBrojClanskeKarte { get; set; }
    }
}

