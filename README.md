# PametnaBiblioteka

Projekat iz predmeta Testiranje softvera (Zadaća 1) - konzolna C# aplikacija za upravljanje bibliotekom.

## Tim i podjela posla
* **Ilhan Lulić, 171-ST** - modul za knjige (`Knjiga.cs`, `KnjigaServis.cs`) i glavni meni (`Program.cs`)
* **Mirza Pupalović, 242-ST** - modul za posudbe (`Posudba.cs`, `PosudbaServis.cs`)
* **Faris Šišić, 268-ST** - modul za korisnike (`Korisnik.cs`, `KorisnikServis.cs`)

## Fajlovi u repozitoriju
* `*.cs` i `PametnaBiblioteka.csproj` - izvorni kod aplikacije
* `Izvjestaj o inspekciji koda.pdf` - izvještaj sa check-listama, tabelom grešaka, metrikama i slikama sa GitHuba
* `Pareto dijagram.png` i `Histogram gresaka.png` - dijagrami grešaka

## Zadaća 2 · Modul 3 (sistem posudbe)

Pokreni aplikaciju pomoću .NET 10 SDK-a:

```bash
dotnet run --project PametnaBiblioteka.csproj
```

Opcija **8** pokreće slanje poruka za aktivne posudbe kojima rok ističe u naredna tri dana (uključujući danas) ili je već istekao. Za svaki rok šalje se najviše jedna poruka prije ili na dan isteka, te najviše jedna nakon isteka. Vraćene knjige preskaču se. Opcija **9** prikazuje poruke za uneseni ID korisnika. Sanduče i posudbe čuvaju se u memoriji tokom rada aplikacije.

### Testovi i pokrivenost

```bash
dotnet test tests/PametnaBiblioteka.Tests/PametnaBiblioteka.Tests.csproj --collect:"XPlat Code Coverage"
```

U lokalnom pokretanju prošlo je **27/27 testnih slučajeva** (17 testnih metoda). Coverlet je izmjerio **98,65% pokrivenosti linija** (441/447) i **84,21% pokrivenosti grana** (192/228) nad kompletnim aplikacijskim projektom, uključujući konzolni meni. Izvještaj se generiše u direktoriju `tests/PametnaBiblioteka.Tests/TestResults`.

Parametrizirani test `SaljeAktivnimPosudbamaUZadanomRoku` pokriva četiri datuma u odnosu na rok. Test `PodsjetnikKoristiZamjenskiObjekatZaPreporuke` koristi `LaznePreporuke` kao zamjenu za modul preporuka. Provjerava da servis zatraži preporuke za pravog korisnika i uključi ih u dostavljenu poruku te da ih pri ponovljenom slanju ne zatraži ponovo.
