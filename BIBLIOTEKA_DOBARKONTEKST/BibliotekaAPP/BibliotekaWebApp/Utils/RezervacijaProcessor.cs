using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Models;

namespace BibliotekaWebApp.Utils
{
    public static class RezervacijaProcessor
    {
        public const int SatiZaPreuzimanje = 72;

        /// <summary>
        /// Obavlja automatsku obradu rezervacija: istekle rezervacije oslobađaju primerak,
        /// a dostupni primerci se dodeljuju najstarijim podobnim rezervacijama.
        /// Ista logika se koristi iz pozadinskog procesa i iz kontrolera.
        /// </summary>
        public static async Task ObradiAsync(
            BibliotekaContext context,
            DateTime? trenutak = null,
            CancellationToken cancellationToken = default)
        {
            var now = trenutak ?? DateTime.Now;

            var sopstvenaTransakcija = context.Database.IsRelational()
                && context.Database.CurrentTransaction == null;

            IDbContextTransaction? transakcija = sopstvenaTransakcija
                ? await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken)
                : null;

            try
            {
                await ObradiIstekleRezervacijeAsync(context, now, cancellationToken);
                await ObradiRezervacijeNaCekanjuAsync(context, now, cancellationToken);

                if (transakcija != null)
                    await transakcija.CommitAsync(cancellationToken);
            }
            catch
            {
                if (transakcija != null)
                    await transakcija.RollbackAsync(cancellationToken);

                throw;
            }
            finally
            {
                if (transakcija != null)
                    await transakcija.DisposeAsync();
            }
        }

        private static async Task ObradiIstekleRezervacijeAsync(
            BibliotekaContext context,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var istekle = await context.Rezervacije
                .Include(r => r.Primerak)
                .Where(r => r.Status == StatusRezervacije.SpremnaZaPreuzimanje
                            && r.RokZaPreuzimanje.HasValue
                            && r.RokZaPreuzimanje.Value <= now)
                .OrderBy(r => r.RokZaPreuzimanje)
                .ThenBy(r => r.Id)
                .ToListAsync(cancellationToken);

            if (istekle.Count == 0)
                return;

            foreach (var rezervacija in istekle)
            {
                rezervacija.Status = StatusRezervacije.Istekla;
                rezervacija.DatumIsteka = now;

                if (rezervacija.Primerak != null
                    && rezervacija.Primerak.Status == (int)StatusPrimerka.Rezervisano)
                {
                    rezervacija.Primerak.Status = (int)StatusPrimerka.Dostupno;
                }
            }

            await context.SaveChangesAsync(cancellationToken);
        }

        private static async Task ObradiRezervacijeNaCekanjuAsync(
            BibliotekaContext context,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var knjigeSaCekanjem = await context.Rezervacije
                .Where(r => r.Status == StatusRezervacije.NaCekanju)
                .Select(r => r.KnjigaID)
                .Distinct()
                .ToListAsync(cancellationToken);

            foreach (var knjigaId in knjigeSaCekanjem)
            {
                while (true)
                {
                    var rezervacija = await context.Rezervacije
                        .Include(r => r.Clan)
                        .Where(r => r.Status == StatusRezervacije.NaCekanju
                                    && r.KnjigaID == knjigaId)
                        .OrderBy(r => r.DatumRezervacije)
                        .ThenBy(r => r.Id)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (rezervacija == null)
                        break;

                    if (!await JePodobnaZaDodeluAsync(context, rezervacija, now, cancellationToken))
                    {
                        rezervacija.Status = StatusRezervacije.Istekla;
                        rezervacija.DatumIsteka = now;
                        await context.SaveChangesAsync(cancellationToken);
                        continue;
                    }

                    var primerak = await context.Primerci
                        .Where(p => p.Status == (int)StatusPrimerka.Dostupno
                                    && p.Knjiga != null
                                    && p.Knjiga.ID == knjigaId
                                    && !context.Rezervacije.Any(r =>
                                        r.PrimerakID == p.ID
                                        && r.Status == StatusRezervacije.SpremnaZaPreuzimanje))
                        .OrderBy(p => p.InventarskiBroj)
                        .ThenBy(p => p.ID)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (primerak == null)
                        break;

                    rezervacija.PrimerakID = primerak.ID;
                    rezervacija.Primerak = primerak;
                    rezervacija.Status = StatusRezervacije.SpremnaZaPreuzimanje;
                    rezervacija.DatumSpremnosti = now;
                    rezervacija.RokZaPreuzimanje = now.AddHours(SatiZaPreuzimanje);

                    primerak.Status = (int)StatusPrimerka.Rezervisano;

                    await context.SaveChangesAsync(cancellationToken);
                }
            }
        }

        private static async Task<bool> JePodobnaZaDodeluAsync(
            BibliotekaContext context,
            Rezervacija rezervacija,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var clan = rezervacija.Clan
                ?? await context.Clanovi.FirstAsync(c => c.Id == rezervacija.ClanID, cancellationToken);

            // Članarina važi i na dan do kog je navedena.
            if (clan.ClanarinaVaziDo.Date < now.Date)
                return false;

            var imaPrekoracenje = await context.Iznajmljivanja
                .AnyAsync(i => i.Clan != null
                               && i.Clan.Id == clan.Id
                               && i.DatumVracanja == null
                               && i.RokZaVracanje < now,
                          cancellationToken);

            if (imaPrekoracenje)
                return false;

            var vecImaSpremanPrimerakZaIstuKnjigu = await context.Rezervacije
                .AnyAsync(r => r.Id != rezervacija.Id
                               && r.ClanID == clan.Id
                               && r.KnjigaID == rezervacija.KnjigaID
                               && r.Status == StatusRezervacije.SpremnaZaPreuzimanje,
                          cancellationToken);

            return !vecImaSpremanPrimerakZaIstuKnjigu;
        }
    }
}
