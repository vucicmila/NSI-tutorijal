using Microsoft.EntityFrameworkCore;
using Models;

namespace BibliotekaWebApp.Utils
{
    public static class RezervacijaUtils
    {
        public const int DaniZaPreuzimanje = 3;
        public const int DaniIznajmljivanja = 14;

        /// <summary>
        /// Dodeljuje oslobođeni primerak prvoj rezervaciji u redu čekanja za datu knjigu.
        /// Ako nema rezervacija, primerak ostaje dostupan. Promene se čuvaju pozivom SaveChanges.
        /// </summary>
        public static async Task<Rezervacija?> DodeliSledecuRezervacijuAsync(
            BibliotekaContext context,
            int knjigaId,
            Primerak primerak)
        {
            var sledeca = await context.Rezervacije
                .Where(r => r.Knjiga!.ID == knjigaId &&
                            r.Status == (int)RezervacijaStatus.Aktivna)
                .OrderBy(r => r.DatumRezervacije)
                .ThenBy(r => r.Id)
                .FirstOrDefaultAsync();

            if (sledeca == null)
            {
                primerak.Status = (int)StatusPrimerka.Dostupno;
                return null;
            }

            sledeca.Primerak = primerak;
            sledeca.Status = (int)RezervacijaStatus.Spremna;
            sledeca.RokZaPreuzimanje = DateTime.Now.AddDays(DaniZaPreuzimanje);
            primerak.Status = (int)StatusPrimerka.Rezervisano;

            return sledeca;
        }
    }
}
