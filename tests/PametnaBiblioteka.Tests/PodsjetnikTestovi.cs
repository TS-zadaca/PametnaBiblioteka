namespace PametnaBiblioteka.Tests;

public class PodsjetnikTestovi
{
    private static readonly DateTime Danas = new(2026, 11, 29);
    private readonly SanducePoruka sanduce = new();
    private readonly KnjigaServis inventar = new();
    private readonly PosudbaServis posudbe;
    private readonly Posudba posudba;

    public PodsjetnikTestovi()
    {
        var korisnici = new KorisnikServis();
        korisnici.RegistrujKorisnika(1, "Ana", "Anić", "ana@example.org");
        inventar.DodajKnjigu(1, "Dina", "Frank Herbert", "SF", 1);
        posudbe = new PosudbaServis(inventar, korisnici);
        posudbe.PosudiKnjigu(1, 1);
        posudba = Assert.Single(posudbe.DajAktivnePosudbe());
    }

    [Theory]
    [InlineData(4, false)]
    [InlineData(3, true)]
    [InlineData(0, true)]
    [InlineData(-1, true)]
    public void SaljeAktivnimPosudbamaUZadanomRoku(int danaDoRoka, bool ocekujePoruku)
    {
        posudba.RokVracanja = Danas.AddDays(danaDoRoka).AddHours(15);
        var servis = new PodsjetnikServis(posudbe, inventar, sanduce);
        Assert.Equal(ocekujePoruku ? 1 : 0, servis.Posalji(Danas));
        Assert.Equal(ocekujePoruku, sanduce.Procitaj(1).Count > 0);
        Assert.Empty(sanduce.Procitaj(2));
        if (ocekujePoruku)
        {
            var poruka = Assert.Single(sanduce.Procitaj(1));
            Assert.Contains("Dina", poruka);
            Assert.Contains(danaDoRoka < 0 ? "istekao" : "Podsjetnik", poruka);
        }
    }

    [Fact]
    public void PonavljanjeSaljeSamoNovuVrstuPodsjetnika()
    {
        posudba.RokVracanja = Danas;
        var servis = new PodsjetnikServis(posudbe, inventar, sanduce);
        Assert.Equal(1, servis.Posalji(Danas.AddDays(-3)));
        Assert.Equal(0, servis.Posalji(Danas));
        Assert.Equal(1, servis.Posalji(Danas.AddDays(1)));
        Assert.Equal(0, servis.Posalji(Danas.AddDays(2)));
        Assert.Equal(2, sanduce.Procitaj(1).Count);
    }

    [Fact]
    public void VracenaKnjigaNemaPodsjetnik()
    {
        posudba.RokVracanja = Danas;
        posudbe.VratiKnjigu(1, 1);
        Assert.Equal(0, new PodsjetnikServis(posudbe, inventar, sanduce).Posalji(Danas));
        Assert.Empty(sanduce.Procitaj(1));
    }

    [Fact]
    public void PodsjetnikKoristiZamjenskiObjekatZaPreporuke()
    {
        posudba.RokVracanja = Danas;
        var preporuke = new LaznePreporuke();
        var servis = new PodsjetnikServis(posudbe, inventar, sanduce, preporuke);

        Assert.Equal(1, servis.Posalji(Danas));
        Assert.Equal(0, servis.Posalji(Danas));
        Assert.Equal(1, Assert.Single(preporuke.ZatrazeniKorisnici));
        Assert.Contains("Preporucene knjige: Fondacija.", Assert.Single(sanduce.Procitaj(1)));
    }

    private sealed class LaznePreporuke : IPreporukaKnjiga
    {
        public List<int> ZatrazeniKorisnici { get; } = new();

        public IReadOnlyList<string> DajPreporuke(int korisnikId)
        {
            ZatrazeniKorisnici.Add(korisnikId);
            return new[] { "Fondacija" };
        }
    }
}
