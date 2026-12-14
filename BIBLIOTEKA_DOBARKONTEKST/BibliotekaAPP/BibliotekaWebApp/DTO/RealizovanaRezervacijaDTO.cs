namespace DTO
{
    public class RealizovanaRezervacijaDTO
    {
        public int Id { get; set; }

        public string Status { get; set; } = string.Empty;

        public int BrojClanskeKarte { get; set; }

        public string? KnjigaIsbn { get; set; }

        public string? PrimerakInventarskiBroj { get; set; }

        public DateTime DatumRealizacije { get; set; }

        public int IznajmljivanjeId { get; set; }
    }
}
