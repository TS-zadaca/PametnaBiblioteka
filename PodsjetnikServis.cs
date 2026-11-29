namespace PametnaBiblioteka;

public interface IPreporukaKnjiga
{
    IReadOnlyList<string> DajPreporuke(int korisnikId);
}

public sealed class PodsjetnikServis(
    PosudbaServis posudbe, KnjigaServis inventar, SanducePoruka sanduce,
    IPreporukaKnjiga? preporuke = null)
{
    private readonly HashSet<(int PosudbaId, DateTime Rok, bool Kasni)> poslani = new();

    public int Posalji(DateTime datum)
    {
        int brojPoruka = 0;
        foreach (var posudba in posudbe.DajAktivnePosudbe())
        {
            DateTime rok = posudba.RokVracanja.Date;
            int danaDoRoka = (rok - datum.Date).Days;
            var kljuc = (posudba.Id, rok, danaDoRoka < 0);
            if (danaDoRoka > 3 || poslani.Contains(kljuc))
                continue;

            string naslov = inventar.knjige.Find(k => k.Id == posudba.KnjigaId)?.Naslov
                ?? $"Knjiga #{posudba.KnjigaId}";
            string stanje = danaDoRoka < 0 ? "Rok vracanja je istekao" : "Podsjetnik za vracanje";
            string poruka = $"{stanje}: {naslov} (rok {rok:dd.MM.yyyy.}).";

            var naslovi = preporuke?.DajPreporuke(posudba.KorisnikId);
            if (naslovi is { Count: > 0 })
                poruka += $" Preporucene knjige: {string.Join(", ", naslovi)}.";

            sanduce.Dostavi(posudba.KorisnikId, poruka);
            poslani.Add(kljuc);
            brojPoruka++;
        }

        return brojPoruka;
    }
}
