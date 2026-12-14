
using Microsoft.EntityFrameworkCore;
using Models;

namespace BibliotekaReservationEvaluationTests.TestData;

public class UiTestDataBuilder
{
    private readonly BibliotekaContext _context;

    public UiTestDataBuilder(BibliotekaContext context)
    {
        _context = context;
    }

    public async Task<Clan> CreateClanAsync()
    {
        var clan = new Clan
        {
            BrojClanskeKarte = await GenerateUniqueMembershipNumberAsync(),
            ImePrezime = $"UI Test Clan {Guid.NewGuid():N}"[..25],
            Email = $"ui{Guid.NewGuid():N}@test.local",
            Telefon = await GenerateUniquePhoneAsync(),
            Adresa = "UI test adresa",
            DatumUclanjenja = DateTime.Today.AddYears(-1),
            ClanarinaVaziDo = DateTime.Today.AddMonths(6),
            BesplatnaClanarina = "Ne"
        };

        _context.Clanovi.Add(clan);
        await _context.SaveChangesAsync();

        return clan;
    }

    public async Task<Knjiga> CreateKnjigaAsync(string naziv)
    {
        var zanr = new Zanr
        {
            Naziv = $"UI zanr {Guid.NewGuid():N}"[..25]
        };

        var autor = new Autor
        {
            ImePrezime = $"UI autor {Guid.NewGuid():N}"[..25],
            DatumRodjenja = new DateTime(1980, 1, 1),
            DrzavaRodjenja = "Srbija",
            MestoRodjenja = "Beograd"
        };

        _context.Zanrovi.Add(zanr);
        _context.Autori.Add(autor);

        await _context.SaveChangesAsync();

        var knjiga = new Knjiga
        {
            Naziv = naziv,
            ISBN = await GenerateUniqueIsbnAsync(),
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
        StatusPrimerka status)
    {
        var primerak = new Primerak
        {
            InventarskiBroj = await GenerateUniqueInventoryNumberAsync(),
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
        DateTime? rokZaVracanje = null)
    {
        var iznajmljivanje = new Iznajmljivanje
        {
            DatumIznajmljivanja = DateTime.Today.AddDays(-7),
            RokZaVracanje = rokZaVracanje ?? DateTime.Today.AddDays(7),
            Clan = clan,
            Primerak = primerak
        };

        primerak.Status = (int)StatusPrimerka.Iznajmljeno;

        _context.Iznajmljivanja.Add(iznajmljivanje);
        await _context.SaveChangesAsync();

        return iznajmljivanje;
    }


    public async Task<UiReservationTestData> CreateUi01ToUi03Async()
    {
        var clanKojiIznajmljuje = await CreateClanAsync();
        var clanZaRezervaciju = await CreateClanAsync();

        //UI01 knjiga bez dostupnih primeraka
        var knjigaUi01 = await CreateKnjigaAsync(
            $"UI01 - Bez dostupnih primeraka {Guid.NewGuid():N}");

        var primerakUi01 = await CreatePrimerakAsync(
            knjigaUi01, StatusPrimerka.Dostupno);

        await CreateIznajmljivanjeAsync(
            clanKojiIznajmljuje,
            primerakUi01,
            DateTime.Today.AddDays(7));

        //UI02 knjiga sa dostupnim primerkom
        var knjigaUi02 = await CreateKnjigaAsync(
            $"UI02 - Dostupan primerak {Guid.NewGuid():N}");

        await CreatePrimerakAsync(
            knjigaUi02, StatusPrimerka.Dostupno);

        //UI03 knjiga bez dostupnih primeraka
        var knjigaUi03 = await CreateKnjigaAsync(
            $"UI03 - Rezervacija knjige {Guid.NewGuid():N}");

        var primerakUi03 = await CreatePrimerakAsync(
            knjigaUi03, StatusPrimerka.Dostupno);

        await CreateIznajmljivanjeAsync(
            clanKojiIznajmljuje,
            primerakUi03,
            DateTime.Today.AddDays(7));

        return new UiReservationTestData
        {
            Ui01NazivKnjige = knjigaUi01.Naziv,
            Ui01Isbn = knjigaUi01.ISBN,
            Ui02NazivKnjige = knjigaUi02.Naziv,
            Ui02Isbn = knjigaUi02.ISBN,
            Ui03NazivKnjige = knjigaUi03.Naziv,
            Ui03Isbn = knjigaUi03.ISBN,
            BrojClanskeKarte = clanZaRezervaciju.BrojClanskeKarte,
            Telefon = clanZaRezervaciju.Telefon
        };
    }


    public async Task<UiReservationTestData> CreateUi04ToUi07Async()
    {
        var sada = DateTime.Now;

        //UI04 prva rezervacija NaCekanju
        var clanUi04NaCekanju = await CreateClanAsync();

        var knjigaUi04NaCekanju = await CreateKnjigaAsync(
            $"UI04 - Na cekanju {Guid.NewGuid():N}");

        var rezervacijaUi04NaCekanju = new Rezervacija
        {
            DatumRezervacije = sada.AddDays(-20),
            Status = StatusRezervacije.NaCekanju,
            Clan = clanUi04NaCekanju,
            Knjiga = knjigaUi04NaCekanju
        };

        _context.Rezervacije.Add(rezervacijaUi04NaCekanju);
        await _context.SaveChangesAsync();


        //UI04 druga rezervacija Realizovana
        var clanUi04Realizovana = await CreateClanAsync();

        var knjigaUi04Realizovana = await CreateKnjigaAsync(
            $"UI04 - Realizovana {Guid.NewGuid():N}");

        var primerakUi04Realizovana = await CreatePrimerakAsync(
            knjigaUi04Realizovana,
            StatusPrimerka.Dostupno);

        var iznajmljivanjeUi04 = await CreateIznajmljivanjeAsync(
            clanUi04Realizovana,
            primerakUi04Realizovana);

        iznajmljivanjeUi04.DatumIznajmljivanja = sada.AddDays(-14);
        iznajmljivanjeUi04.RokZaVracanje = sada.AddDays(7);

        var rezervacijaUi04Realizovana = new Rezervacija
        {
            DatumRezervacije = sada.AddDays(-15),
            DatumSpremnosti = sada.AddDays(-14),
            DatumRealizacije = sada.AddDays(-14),
            Status = StatusRezervacije.Realizovana,
            Clan = clanUi04Realizovana,
            Knjiga = knjigaUi04Realizovana,
            Primerak = primerakUi04Realizovana,
            Iznajmljivanje = iznajmljivanjeUi04
        };

        _context.Rezervacije.Add(rezervacijaUi04Realizovana);
        await _context.SaveChangesAsync();


        //UI05 rezervacija spremna za preuzimanje
        //koristi se za proveru detalja rezervacije
        var clanUi05 = await CreateClanAsync();

        var knjigaUi05 = await CreateKnjigaAsync(
            $"UI05 - Detalji rezervacije {Guid.NewGuid():N}");

        var primerakUi05 = await CreatePrimerakAsync(
            knjigaUi05,
            StatusPrimerka.Rezervisano);

        var rezervacijaUi05 = new Rezervacija
        {
            DatumRezervacije = sada.AddDays(-10),
            DatumSpremnosti = sada.AddMinutes(-5),
            RokZaPreuzimanje = sada.AddHours(72).AddMinutes(-5),
            Status = StatusRezervacije.SpremnaZaPreuzimanje,
            Clan = clanUi05,
            Knjiga = knjigaUi05,
            Primerak = primerakUi05
        };

        _context.Rezervacije.Add(rezervacijaUi05);
        await _context.SaveChangesAsync();


        //UI06 rezervacija spremna za preuzimanje
        //koristi se za proveru realizacije kroz ui
        var clanUi06 = await CreateClanAsync();

        var knjigaUi06 = await CreateKnjigaAsync(
            $"UI06 - Realizacija rezervacije {Guid.NewGuid():N}");

        var primerakUi06 = await CreatePrimerakAsync(
            knjigaUi06,
            StatusPrimerka.Rezervisano);

        var rezervacijaUi06 = new Rezervacija
        {
            DatumRezervacije = sada.AddDays(-5),
            DatumSpremnosti = sada.AddMinutes(-5),
            RokZaPreuzimanje = sada.AddHours(72).AddMinutes(-5),
            Status = StatusRezervacije.SpremnaZaPreuzimanje,
            Clan = clanUi06,
            Knjiga = knjigaUi06,
            Primerak = primerakUi06
        };

        _context.Rezervacije.Add(rezervacijaUi06);
        await _context.SaveChangesAsync();


        //UI07 istekla rezervacija
        var clanUi07 = await CreateClanAsync();

        var knjigaUi07 = await CreateKnjigaAsync(
            $"UI07 - Istekla rezervacija {Guid.NewGuid():N}");

        var rezervacijaUi07 = new Rezervacija
        {
            DatumRezervacije = sada.AddDays(-2),
            DatumIsteka = sada.AddDays(-1),
            Status = StatusRezervacije.Istekla,
            Clan = clanUi07,
            Knjiga = knjigaUi07
        };

        _context.Rezervacije.Add(rezervacijaUi07);
        await _context.SaveChangesAsync();


        return new UiReservationTestData
        {
            Ui04RezervacijaNaCekanjuID =
                rezervacijaUi04NaCekanju.Id,

            Ui04RezervacijaRealizovanaID =
                rezervacijaUi04Realizovana.Id,

            Ui05RezervacijaID =
                rezervacijaUi05.Id,

            Ui05ImeClana =
                clanUi05.ImePrezime ?? "",

            Ui05NazivKnjige =
                knjigaUi05.Naziv ?? "",

            Ui05InventarskiBroj =
                primerakUi05.InventarskiBroj ?? "",

            Ui06RezervacijaID =
                rezervacijaUi06.Id,

            Ui06NazivKnjige =
                knjigaUi06.Naziv ?? "",

            Ui07RezervacijaID =
                rezervacijaUi07.Id,

            Ui07NazivKnjige =
                knjigaUi07.Naziv ?? ""
        };
    }


    private async Task<int> GenerateUniqueMembershipNumberAsync()
    {
        int broj;

        do
        {
            broj = Random.Shared.Next(100, 100001);
        }
        while (await _context.Clanovi.AnyAsync(
            c => c.BrojClanskeKarte == broj));

        return broj;
    }

    private async Task<string> GenerateUniquePhoneAsync()
    {
        string telefon;

        do
        {
            telefon = $"06{Random.Shared.Next(10000000, 99999999)}";
        }
        while (await _context.Clanovi.AnyAsync(
            c => c.Telefon == telefon));

        return telefon;
    }

    private async Task<string> GenerateUniqueIsbnAsync()
    {
        string isbn;

        do
        {
            isbn = Random.Shared.NextInt64(
                1_000_000_000_000,
                10_000_000_000_000
            ).ToString();
        }
        while (await _context.Knjige.AnyAsync(
            k => k.ISBN == isbn));

        return isbn;
    }

    private async Task<string> GenerateUniqueInventoryNumberAsync()
    {
        string broj;

        do
        {
            broj = $"UI-{Guid.NewGuid():N}"[..25];
        }
        while (await _context.Primerci.AnyAsync(
            p => p.InventarskiBroj == broj));

        return broj;
    }
}
