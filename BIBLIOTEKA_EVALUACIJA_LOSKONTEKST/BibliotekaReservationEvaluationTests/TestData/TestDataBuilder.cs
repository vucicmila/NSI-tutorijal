
using Microsoft.EntityFrameworkCore;
using Models;

namespace BibliotekaReservationEvaluationTests.TestData;

public class TestDataBuilder
{
    private readonly BibliotekaContext _context;

    public TestDataBuilder(BibliotekaContext context)
    {
        _context = context;
    }

    public async Task<Clan> CreateClanAsync(
        int? brojClanskeKarte = null,
        string? telefon = null,
        DateTime? clanarinaVaziDo = null)
    {
       int broj = brojClanskeKarte
            ?? await GenerateUniqueMembershipNumberAsync();

        string brojTelefona = telefon
            ?? await GenerateUniquePhoneAsync();

        var clan = new Clan
        {
            BrojClanskeKarte = broj,
            ImePrezime = $"Test Clan {broj}",
            Email = $"clan{broj}@test.local",
            Telefon = brojTelefona,
            Adresa = "Test adresa",
            DatumUclanjenja = DateTime.Today.AddYears(-1),
            ClanarinaVaziDo = clanarinaVaziDo ?? DateTime.Today.AddMonths(6),
            BesplatnaClanarina = "Ne"
        };

        _context.Clanovi.Add(clan);
        await _context.SaveChangesAsync();

        return clan;
    }

    public async Task<Zanr> CreateZanrAsync(string? naziv = null)
    {
        var zanr = new Zanr
        {
            Naziv = naziv ?? $"Test zanr {Guid.NewGuid():N}"
        };

        _context.Zanrovi.Add(zanr);
        await _context.SaveChangesAsync();

        return zanr;
    }

    public async Task<Autor> CreateAutorAsync(string? imePrezime = null)
    {
        var autor = new Autor
        {
            ImePrezime = imePrezime ?? $"Test autor {Guid.NewGuid():N}",
            DatumRodjenja = new DateTime(1980, 1, 1),
            DrzavaRodjenja = "Srbija",
            MestoRodjenja = "Beograd"
        };

        _context.Autori.Add(autor);
        await _context.SaveChangesAsync();

        return autor;
    }

    public async Task<Knjiga> CreateKnjigaAsync(
        Zanr? zanr = null,
        Autor? autor = null,
        string? isbn = null,
        string? naziv = null)
    {
        zanr ??= await CreateZanrAsync();
        autor ??= await CreateAutorAsync();

        var knjiga = new Knjiga
        {
            Naziv = naziv ?? $"Test knjiga {Guid.NewGuid():N}",
            ISBN = isbn ?? await GenerateUniqueIsbnAsync(),
            GodinaIzdavanja = 2020,
            Jezik = "Srpski",
            Zanr = zanr,
            Autor = autor,
            PrimerciKnjige = new List<Primerak>()
        };

        _context.Knjige.Add(knjiga);
        await _context.SaveChangesAsync();

        return knjiga;
    }

    public async Task<Primerak> CreatePrimerakAsync(
        Knjiga knjiga,
        StatusPrimerka status = StatusPrimerka.Dostupno,
        string? inventarskiBroj = null)
    {
        var primerak = new Primerak
        {
            InventarskiBroj = inventarskiBroj ?? await GenerateUniqueInventoryNumberAsync(),
            DatumNabavke = DateTime.Today.AddYears(-1),
            Status = (int)status,
            Knjiga = knjiga
        };

        _context.Primerci.Add(primerak);
        await _context.SaveChangesAsync();

        return primerak;
    }

    public async Task<Iznajmljivanje> CreateIznajmljivanjeAsync(
        Clan clan,
        Primerak primerak,
        DateTime? datumIznajmljivanja = null,
        DateTime? rokZaVracanje = null,
        DateTime? datumVracanja = null)
    {
        var iznajmljivanje = new Iznajmljivanje
        {
            DatumIznajmljivanja = datumIznajmljivanja ?? DateTime.Today.AddDays(-7),
            RokZaVracanje = rokZaVracanje ?? DateTime.Today.AddDays(7),
            DatumVracanja = datumVracanja,
            Clan = clan,
            Primerak = primerak
        };

        if (datumVracanja == null)
        {
            primerak.Status = (int)StatusPrimerka.Iznajmljeno;
        }

        _context.Iznajmljivanja.Add(iznajmljivanje);
        await _context.SaveChangesAsync();

        return iznajmljivanje;
    }

    private async Task<int> GenerateUniqueMembershipNumberAsync()
    {
        int broj;

        do
        {
            broj = 100 + (int)(Guid.NewGuid().GetHashCode() & 0x7FFFFFFF) % 99901;
        }
        while (_context.Clanovi.Local.Any(c => c.BrojClanskeKarte == broj)
            || await _context.Clanovi.AnyAsync(c => c.BrojClanskeKarte == broj));

        return broj;
    }

    private async Task<string> GenerateUniquePhoneAsync()
    {
        string telefon;

        do
        {
            telefon = $"06{Random.Shared.Next(10000000, 99999999)}";
        }
        while (_context.Clanovi.Local.Any(c => c.Telefon == telefon)
            || await _context.Clanovi.AnyAsync(c => c.Telefon == telefon));

        return telefon;
    }

    
    private async Task<string> GenerateUniqueIsbnAsync()
    {
        string isbn;

        do
        {
            isbn = Random.Shared.NextInt64(1_000_000_000_000, 10_000_000_000_000)
                .ToString();
        }
        while (_context.Knjige.Local.Any(k => k.ISBN == isbn)
            || await _context.Knjige.AnyAsync(k => k.ISBN == isbn));

        return isbn;
    }


    private async Task<string> GenerateUniqueInventoryNumberAsync()
    {
        string inventarskiBroj;

        do
        {
            inventarskiBroj = $"TEST-{Guid.NewGuid():N}"[..25];
        }
        while (_context.Primerci.Local.Any(p => p.InventarskiBroj == inventarskiBroj)
            || await _context.Primerci.AnyAsync(p => p.InventarskiBroj == inventarskiBroj));

        return inventarskiBroj;
    }
}
