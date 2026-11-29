namespace PametnaBiblioteka;

public sealed class SanducePoruka
{
    private readonly Dictionary<int, List<string>> sanducad = new();

    internal void Dostavi(int korisnikId, string poruka)
    {
        if (!sanducad.TryGetValue(korisnikId, out var poruke))
        {
            poruke = new List<string>();
            sanducad.Add(korisnikId, poruke);
        }

        poruke.Add(poruka);
    }

    public IReadOnlyList<string> Procitaj(int korisnikId)
    {
        return sanducad.TryGetValue(korisnikId, out var poruke)
            ? poruke.AsReadOnly()
            : Array.Empty<string>();
    }
}
