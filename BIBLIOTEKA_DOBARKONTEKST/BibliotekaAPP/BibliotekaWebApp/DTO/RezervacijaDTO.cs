namespace DTO
{
    public class RezervacijaDTO
    {
        public int Id { get; set; }

        public int BrojClanskeKarte { get; set; }

        public string? ImePrezimeClana { get; set; }

        public string? Telefon { get; set; }

        public string? KnjigaIsbn { get; set; }

        public string? NazivKnjige { get; set; }

        public DateTime DatumRezervacije { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? PrimerakInventarskiBroj { get; set; }

        public DateTime? DatumSpremnosti { get; set; }

        public DateTime? RokZaPreuzimanje { get; set; }

        public DateTime? DatumRealizacije { get; set; }

        public DateTime? DatumIsteka { get; set; }

        public int? IznajmljivanjeId { get; set; }
    }
}
