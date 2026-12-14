namespace DTO
{
    public class RezervacijaDTO
    {
        public int Id { get; set; }
        public DateTime DatumRezervacije { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? RokZaPreuzimanje { get; set; }
        public DateTime? DatumRealizacije { get; set; }
        public DateTime? DatumOtkazivanja { get; set; }
        public int? PozicijaNaListi { get; set; }
        public KnjigaRezervacijeDTO? Knjiga { get; set; }
        public ClanRezervacijeDTO? Clan { get; set; }
        public PrimerakRezervacijeDTO? Primerak { get; set; }
    }

    public class KnjigaRezervacijeDTO
    {
        public int ID { get; set; }
        public string? Naziv { get; set; }
        public string? ISBN { get; set; }
        public string? Autor { get; set; }
    }

    public class ClanRezervacijeDTO
    {
        public int BrojClanskeKarte { get; set; }
        public string? ImePrezime { get; set; }
        public string? Telefon { get; set; }
    }

    public class PrimerakRezervacijeDTO
    {
        public int ID { get; set; }
        public string? InventarskiBroj { get; set; }
    }
}
