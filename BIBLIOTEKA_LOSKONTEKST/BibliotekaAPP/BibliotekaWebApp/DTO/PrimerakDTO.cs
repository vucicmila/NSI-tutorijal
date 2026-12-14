using System.ComponentModel.DataAnnotations;
using Models;

namespace DTO
{
    public class PrimerakDTO
    {
        public DateTime? DatumNabavke { get; set; }

        public bool URestauraciji { get; set; } = false;

        public string? KnjigaISBN { get; set; }
    }
}