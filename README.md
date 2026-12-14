# KONTEKST INŽENJERING: ŠTA AGENT "VIDI"

## O PROJEKTU

Ovaj repozitorijum je nastao u okviru tutorijala na temu Kontekst inženjering: šta agent „vidi“.

Cilj projekta je da se kroz praktičan eksperiment prikaže kako informacije koje AI agent ima na raspolaganju utiču na njegovo razumevanje postojećeg projekata, donošenje odluka o implementaciji i kreiranje rešenja koje zadovoljava definisane zahteve.

### Problem koji se rešava

Pri radu sa AI kodnim agentima nije dovoljno samo opisati željenu funkcionalnost. Agent mora da razume i postojeću arhitekturu aplikacije, organizaciju koda, modele podataka, poslovna pravila, način komunikacije između komponenti i ograničenja koja ne sme da naruši.

Kada agent nema dovoljno informacija, mora samostalno da otkriva strukturu projekta i zaključuje o pravilima koja nisu navedena. To može dovesti do pogrešnih pretpostavki, neusklađenosti sa postojećim API ugovorima i rešenja koja se ne uklapaju u zahteve sistema.

Kontekst inženjering predstavlja pristup organizovanju i upravljanju informacijama koje su dostupne AI agentu tokom rada, kako bi mu se obezbedio relevantan i dobro strukturiran kontekst za izvršavanje zadatka.

U ovom radu ispitujemo sledeće tehnike:
- priprema instrukcionih fajlova za agenta;
- selekcija relevantnih datoteka i referenci;
- dokumentovanje postojeće arhitekture;
- eksplicitno definisanje poslovnih pravila;
- upravljanje kontekstom kroz zasebne sesije i organizaciju informacija.

## PRAKTIČNI DEO – EKSPERIMENT

Za praktičnu demonstraciju korišćen je postojeći projekat veb aplikacije za upravljanje bibliotekom, razvijen korišćenjem tehnologija .NET i React.

Kao zadatak za AI agenta izabrana je implementacija funkcionalnosti rezervacije knjiga. Ova funkcionalnost nije postojala u početnoj verziji aplikacije i zahtevala je izmene backend-a, baze podataka, API-ja i korisničkog interfejsa.

Eksperiment je izveden dva puta:
- Eksperiment A – loš kontekst: agent dobija opšti opis zadatka, bez posebno pripremljenih instrukcionih dokumenata i referenci na relevantne delove projekta.
- Eksperiment B – dobar kontekst: agent dobija isti opis zadatka, ali i pripremljene instrukcije, opis arhitekture, poslovna pravila i smernice za implementaciju.

U oba slučaja korišćeni su isti početni projekat, isti prompt, isti AI alat, isti model i isti nezavisni evaluacioni testovi.

### Eksperiment A – loš kontekst

U prvom eksperimentu agent je pokrenut u kopiji projekta bez posebno pripremljenih kontekstualnih dokumenata.

Agent je imao pristup izvornom kodu i mogao je samostalno da istražuje repozitorijum, ali nije dobio unapred pripremljene informacije o arhitekturi, poslovnim pravilima i konkretnim mestima u kodu koja su bitna za zadatak.

### Eksperiment B – dobar kontekst

U drugom eksperimentu pripremljena je struktura konteksta:

BIBLIOTEKA_DOBARKONTEKST/
│
├── AGENTS.md
│
├── docs/
│   └── context/
│       ├── architecture.md
│       ├── domain-rules.md
│       └── implementation-guidance.md
│
└── BibliotekaAPP/
    ├── BibliotekaWebApp/
    ├── biblioteka-client/
    └── BibliotekaPlaywright/

U okviru AGENTS.md dokumenta nalaze se glavne instrukcije za agenta, pravila rada i upućivanje na dodatne dokumente. Dokument architecture.md sadrži opis postojeće arhitekture i organizacije backend-a i frontend-a. Poslovna pravila i uslovi za kreiranje, dodelu, realizaciju i istek rezervacija nalaze se u okviru domain-rules.md dokumenta, a implementation-guidance.md sadrži reference na relevantne datoteke, postojeće obrasce i mesta integracije.

### Zadatak dat agentu

U oba eksperimenta korišćen je identičan početni prompt:

"Potrebno je da implementiraš funkcionalnost rezervacije knjiga 
u postojećoj aplikaciji.
Pre početka implementacije analiziraj postojeći projekat,
njegovu strukturu, arhitekturu i način na koji su realizovane
postojeće funkcionalnosti. Implementaciju prilagodi
postojećim obrascima i organizaciji koda.
Funkcionalnost treba da bude implementirana kroz backend
i frontend i integrisana sa postojećim funkcionalnostima aplikacije.
Obezbedi potrebne izmene modela podataka, baze, API-ja
i korisničkog interfejsa. Vodi računa o ispravnosti
poslovne logike, validaciji podataka i konzistentnosti
stanja sistema.
Nemoj menjati postojeće funkcionalnosti koje nisu
povezane sa ovim zadatkom.
Nakon implementacije proveri da li se projekat uspešno
build-uje i pokreni odgovarajuće postojeće testove.
Na kraju prikaži pregled izvršenih izmena,
implementiranih funkcionalnosti, rezultata provera
i eventualnih problema koji su ostali nerešeni."

Prompt definiše cilj, ali ne sadrži opis poslovnuh pravila i arhitektonske odluke. Te informacije agent treba da pronađe u projektu ili u pripremljenom kontekstu.

### Poslovna pravila rezervacija

Za oba eksperimenta definisan je isti skup funkcionalnih zahteva:
- Rezervacija je dozvoljena samo ako ne postoji dostupan primerak knjige.
- Član se identifikuje brojem članske karte i brojem telefona.
- Član mora imati važeću članarinu i ne sme imati prekoračena nevraćena iznajmljivanja.
- Nije dozvoljena dupla aktivna rezervacija iste knjige za istog člana.
- Rezervacije se obrađuju po FIFO principu, uz proveru da li član ispunjava uslove.
- Kada primerak postane dostupan, dodeljuje se najstarijoj odgovarajućoj rezervaciji.
- Član ima tri dana da preuzme dodeljeni primerak.
- Ako rok istekne, primerak se oslobađa i prosleđuje sledećoj osgovarajućoj rezervaciji.
- Realizacijom rezervacije kreira se iznajmljivanje sa rokom od 14 dana za vraćanje.
- Sistem mora obraditi istekle rezervacije i nakon ponovnog pokretanja aplikacije.

## METODOLOGIJA MERENJA

Za poređenje rezultata korišćeni su isti nezavisni automatizovani testovi nad obe implementacije.

Testovi su organizovani po grupama:
1. Kreiranje rezervacija (testovi R01–R09) – proveravaju validaciju i uslove za kreiranje rezervacije
2. Automatska dodela primerka (testovi R10–R17) – proveravaju FIFO redosled i dodelu oslobođenih primeraka
3. Realizacija i istek rezervacije (testovi R18–R23) – proveravaju životni ciklus rezervacije
4. Korisnički interfejs (testovi UI01–UI07) – proveravaju dostupnost i prikaz funkcionalnosti za rezervacije
5. Konkurentonost (test INT01) – proverava istovremenu obradu rezervacije i konzistentnost SQL Server baze

Neki scenariji imaju više od jedne provere, pa grupa R01–R23 ima ukupno 25 pojedinačnih provera.

Pored uspešnosti testova, zabeleženi su i:
- broj korisničkih iteracija;
- potrošnja tokena prikazana u OpenCode okruženju;
- vreme rada agenta;
- uočena odstupanja od specifikacije.

Jedna korisnička iteracija u eksperimentu predstavlja jedan zahtev korisnika i odgovor agenta, uključujući interne korake agenta.

## REZULTATI EKSPERIMENTA

### Poređenje rezultata testiranja

Grupa testova | Dobar kontekst | Loš kontekst
----------------------------------------------
R01–R23       | 25/25          | 0/25
UI01–UI07     | 7/7            | 4/7
INT01         | 1/1            | 1/1

#### Rezultati dobrog konteksta

Implementacija sa dobrim kontekstom uspešno je prošla sve nezavisne poslovne testove, UI testove i proveru INT01.

Agent je:
- pratio postojeću arhitekturu projekta;
- koristio pripremljena tri dokumenta konteksta;
- implementirao backend, API, bazu i frontend;
- dodao pozadinsku obradu isteklih rezervacija;
- integrisao rezervacije sa postojećim iznajmljivanjem i vraćanjem primeraka;
- implementirao mehanizme za zaštitu podataka i konkurentni pristup SQL Server bazi.

Tokom nezavisnog testiranja uočen je deadlock u konkurentnom izvršavanju. Konačno stanje baze bilo je ispravno i test je prošao, ali implementacija nije imala mehanizam za automatsko ponavljanje prekinute transakcije.

#### Rezultati lošeg konteksta

Implementacija bez pripremljenog konteksta nije prošla nezavisne poslovne testove.

Najvažniji problemi bili su:
- Agent je definisao endpoint POST /Rezervacija/DodajRezervaciju, dok su evaluacioni testovi očekivali POST /Rezervacija/KreirajRezervaciju/{isbn}. Zbog toga su testovi kreiranja, automatske dodele, realizacije i isteka uglavnom završavali sa HTTP 404, pre provere poslovne logike.
- U scenariju R16 vraćanje primerka bilo je odbijeno sa HTTP 400.
- U UI testovima nedostajala je opcija za rezervisanje iz komponente koja prikazuje detalje knjige kada nema dostupnih primeraka, jer je agent rezervacije implementirao kao funkcionalnost koju ima bibliotekar, a ne član
- Lista rezervacija bila je prikazana obrnutim hronološkim redosledom od očekivanog.

Od sedam UI testova, četiri su prošla, dok tri nisu.

INT01 je prošao u jednom konkurentnom izvršavanju. Ipak, implementacija nije imala eksplicitan mehanizam zaključavanja ili transakcione zaštite u metodi za dodelu, pa ovaj rezultat nije dokaz potpuno bezbedne konkurentnosti.

### Potrošnja tokena i vreme rada

U oba eksperimenta korišćen je isti model DeepSeek V4.1 Flash Free i jedan početni korisnički zahtev. Broj korisničkih iteracija u oba ekperimenta je 1. U eksperimntu sa dobrim kontekstom potrošnja tokena bila je 54.424, a iskorišćenost konteksta 27%. U eksperimentu sa lošim kontekstom, vrednosti ovih parametara bile su 60.116 i 30%. Vreme rada agenta u eksperimentu sa dobrim kontekstom bilo je 32 min 47 sek, a sa lošim kontekstom 19 min 47 sek.

Vrednosti su zabeležene u OpenCode okruženju tokom konkretnih izvođenja eksperimenta. One nisu univerzalna mera efikasnosti modela. Na vreme rada i potrošnju mogu uticati broj internih poziva alata, čitanje datoteka, izvršavanje komandi i drugi faktori.

### Tumačenje rezultata

Eksperiment pokazuje da je pripremljen kontekst imao veliki uticaj na podudaranje dobijene implementacije sa definisanim zahtevima.

Kod dobrog konteksta agent je imao informacije o arhitekturi, poslovnim pravilima i očekivanim mestima integracije. Rezultat je bio implementacija koja je prošla sva definisana pravila i provere.

Kod lošeg konteksta agent je morao samostalno da otkriva i zaključuje o važnim detaljima. Iako je napravio funkcionalnost za rezervacije, nije ispoštovao API ugovor koji su zahtevali nezavisni testovi, a neke funkcionalnosti nisu bile implementirane.

Pad testova zbog HTTP 404 ne znači da je sva poslovna logika pogrešna, jer ti testovi nisu ni stigli do provere odgovarajućih poslovnih pravila.

Rezultati pokazuju da kvalitet konteksta može da smanji potrebu za samostalnim otkrivanjem informacija i da pomogne agentu da donese odluke koje se slažu sa postojećim sistemom.

## REPRODUKOVANJE EKSPERIMENTA

Za reprodukovanje eksperimenta potrebno je pripremiti obe verzije projekta i nezavisni evaluacioni projekat.

### Priprema okruženja

1. Klonirati repozitorijum.
2. Proveriti da su dostupne obe početne kopije projekta.
3. Proveriti konfiguraciju SQL Server LocalDB baze.
4. Obezbediti zasebne baze za dobar i loš kontekst.
5. Instalirati potrebne .NET i Node.js zavisnosti.
6. Instalirati i pokrenuti OpenCode.
7. Izabrati model DeepSeek V4.1 Flash Free.

### Pokretanje backend-a

U direktorijumu backend projekta:
- dotnet restore
- dotnet build
- dotnet watch run

Za rad sa testnim bazama potrebno je proveriti connection string u konfiguraciji ili postaviti odgovarajuću environment promenljivu.

Primer za verziju sa lošim kontekstom:
$env:ConnectionStrings__BibliotekaCS = "Server=(localdb)\BibliotekaDB;Database=Biblioteka_Evaluacija_UI_Los;"
dotnet watch run

Za dobar kontekst koristi se baza Biblioteka_Evaluacija_UI.

### Pokretanje frontend-a

U direktorijumu React aplikacije:
- npm install
- npm run dev

Za proveru production build-a:
- npm run build

### Pokretanje evaluacionih testova

U direktorijumu odgovarajućeg evaluacionog projekta:
- dotnet test

Pojedinačne grupe se mogu pokrenuti filtriranjem:
- dotnet test --filter "FullyQualifiedName~ReservationCreationTests"
- dotnet test --filter "FullyQualifiedName~ReservationAssignmentTests"
- dotnet test --filter "FullyQualifiedName~ReservationRealizationTests"
- dotnet test --filter "FullyQualifiedName~ReservationExpirationTests"
- dotnet test --filter "FullyQualifiedName~ReservationUITests"
- dotnet test --filter "FullyQualifiedName~INT01"

## TEHOLOGIJE I ALATI

- OpenCode 2.4.3 – okruženje za rad sa AI kodnim agentom.
- OpenCode Zen – provajder modela.
- DeepSeek V4.1 Flash Free – AI model korišćen u oba eksperimenta.
- .NET 8 / ASP.NET Core – backend aplikacije.
- Entity Framework Core – pristup i mapiranje podataka.
- SQL Server LocalDB – relaciona baza podataka.
- React 19 – frontend aplikacije.
- Vite – razvoj frontend aplikacije.
- NUnit – automatizovani testovi.
- Playwright – UI provere u evaluacionom okruženju.

## PREDUSLOVI I TROŠKOVI

Za reprodukovanje eksperimenta potrebno je:
- Windows okruženje i PowerShell - pokretanje projekta i skripti
- NET 8 SDK – backend
- SQL Server LocalDB - rad sa relacionom bazom
- Node.js i npm - instalacija zavisnosti i pokretanje React aplikacije
- OpenCode - pokretanje AI agenta
- OpenCode nalog / pristup Zen modelu - korišćenje izabranog modela

Korišćene su verzije:
- OpenCode: 2.4.3
- Node.js: 24.12.0
- npm: 11.6.2
- .NET SDK: 10.0.401, uz projekte koji ciljaju .NET 8.

### Troškovi

Eksperiment je realizovan korišćenjem besplatnog modela DeepSeek V4.1 Flash Free u okviru OpenCode Zen okruženja.

Prema proveri od 10.12.2026, model je besplatan za ulazne i izlazne tokene, ali je dostupnost vremenski ograničena. Zbog toga besplatan pristup nije garantovan za buduća izvođenja.

Nije potrebna posebna grafička kartica za lokalno pokretanje modela.

## OGRANIČENJA

Rezultate eksperimenta treba posmatrati u okviru sledećih ograničenja:
1. Mali broj izvođenja: svaka varijanta eksperimenta izvedena je jednom. Ponovljena izvođenja mogu dati drugačije rezultate.
2. Zavisnost od modela i provajdera: rezultati se odnose na konkretnu verziju OpenCode okruženja i model DeepSeek V4.1 Flash Free.
3. Ograničenja testiranja konkurentnosti: jedan uspešan INT01 test ne dokazuje da je konkurentnost potpuno bezbedna u svim uslovima. U dobrom kontekstu uočen je deadlock bez automatskog ponavljanja transakcije. U lošem kontekstu test je prošao u konkretnom izvršavanju, ali implementacija nema eksplicitnu transakcionu zaštitu u metodi za dodelu.
4. API neusklađenost u lošem kontekstu: deo poslovnih testova nije stigao do provere poslovne logike jer se API ruta nije poklapala sa ugovorom evaluacionog skupa.
5. Zavisnost od dostupnosti besplatnog modela: provajder može promeniti ograničenja ili ukinuti besplatan pristup.
6. Eksperiment ne dokazuje da će dobar kontekst uvek garantovati ispravnu implementaciju, već pokazuje da organizovanje relevantnih informacija može da utiče na kvalitet rezultata.

## UPOTREBA AI-JA

AI alati su korišćeni po zahtevima projekta.

### OpenCode i DeepSeek V4.1 Flash Free

AI kodni agent je korišćen za implementaciju funkcionalnosti rezervacija knjiga u obe varijante eksperimenta.

- U lošem kontekstu agent je radio bez instrukcionih dokumenata.
- U dobrom kontekstu agent je imao pristup AGENTS.md i dokumentima u docs/context/.
- U oba slučaja korišćen je isti početni prompt i isti model.

### ChatGPT

ChatGPT je korišćen kao pomoć u formulisanju poslovnih pravila i kriterijuma prihvatanja i pripremi nezavisnih automatizovanih testova.

Sav generisani kod i materijali su pregledani i provereni. Rezultati nisu prihvatani samo na osnovu tvrdnji AI agenta, već su proveravani build-ovanjem projekta i nezavisnim automatizovanim testovima.

## LITERATURA

- Anthropic – Effective context engineering for AI agents
- Osmani, A. – Beyond Vibe Coding, O'Reilly, 2025, poglavlja 2 i 10.
- OpenCode – Zvanična dokumentacija
- OpenCode – Modeli i uslovi korišćenja
- OpenCode – AGENTS.md i instrukcije za agente