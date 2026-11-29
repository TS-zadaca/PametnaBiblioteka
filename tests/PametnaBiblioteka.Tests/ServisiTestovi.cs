namespace PametnaBiblioteka.Tests;

public class ServisiTestovi
{
    private readonly KnjigaServis inventar = new();
    private readonly KorisnikServis korisnici;
    private readonly PosudbaServis posudbe;

    public ServisiTestovi()
    {
        korisnici = new KorisnikServis(id => PosudbeKorisnika(id));
        posudbe = new PosudbaServis(inventar, korisnici);
        korisnici.RegistrujKorisnika(1, "Ana", "Anić", "ana@example.org");
        inventar.DodajKnjigu(1, "Dina", "Frank Herbert", "SF", 2);
    }

    private bool PosudbeKorisnika(int id) =>
        posudbe.DajAktivnePosudbe().Exists(p => p.KorisnikId == id);

    [Theory]
    [InlineData("DINA")]
    [InlineData("herbert")]
    [InlineData("sf")]
    public void PretragaPodrzavaNaslovAutoraIZanr(string pojam) =>
        Assert.Equal(1, Assert.Single(inventar.PretraziKnjige(pojam)).Id);

    [Fact]
    public void OdbijaNeispravneIDuplikatKnjige()
    {
        inventar.DodajKnjigu(1, "Druga", "Autor", "Roman", 1);
        inventar.DodajKnjigu(2, "", "Autor", "Roman", 1);
        inventar.DodajKnjigu(3, "Naslov", "Autor", "Roman", 0);
        Assert.Equal("Dina", Assert.Single(inventar.knjige).Naslov);
        Assert.Empty(inventar.PretraziKnjige(" "));
        Assert.False(inventar.DaLiJeDostupna(9));
    }

    [Fact]
    public void AzuriranjeZadrzavaBrojPosudjenihPrimjeraka()
    {
        posudbe.PosudiKnjigu(1, 1);
        inventar.AzurirajKnjigu(99, "Dina", "Autor", "SF", 3);
        inventar.AzurirajKnjigu(1, "Dina", "Autor", "SF", 0);
        Assert.Equal(2, inventar.knjige[0].UkupnoPrimjeraka);
        inventar.AzurirajKnjigu(1, "Dina 2", "Frank Herbert", "SF", 4);
        Assert.Equal("Dina 2", inventar.knjige[0].Naslov);
        Assert.Equal(3, inventar.knjige[0].DostupnoPrimjeraka);
        Assert.True(inventar.DaLiJeDostupna(1));
    }

    [Fact]
    public void BrisanjeKnjigeCekaPovrat()
    {
        posudbe.PosudiKnjigu(1, 1);
        inventar.ObrisiKnjigu(1);
        inventar.ObrisiKnjigu(9);
        Assert.Single(inventar.knjige);
        posudbe.VratiKnjigu(1, 1);
        inventar.ObrisiKnjigu(1);
        Assert.Empty(inventar.knjige);
    }

    [Fact]
    public void KorisniciSeSortirajuIMijenjajuUlogu()
    {
        korisnici.RegistrujKorisnika(2, " Ivo ", "Abić", "ivo@example.org");
        Assert.Equal(new[] { 2, 1 }, korisnici.PrikaziSveKorisnike().Select(k => k.Id));
        korisnici.DodijeliUlogu(2, UlogaKorisnika.Administrator);
        var korisnik = korisnici.AzurirajKorisnika(2, "Ivan", "Abić", "ivan@example.org");
        Assert.Equal("Ivan", korisnik.Ime);
        Assert.Equal(UlogaKorisnika.Administrator, korisnik.Uloga);
        korisnici.ObrisiKorisnika(2);
        Assert.Null(korisnici.PronadjiKorisnika(2));
    }

    [Theory]
    [InlineData(0, "Ana", "ana@example.org", 1)]
    [InlineData(3, "A", "ana@example.org", 1)]
    [InlineData(3, "Ana1", "ana@example.org", 1)]
    [InlineData(3, "Ana", "pokvaren email", 1)]
    [InlineData(3, "Ana", "ana@localhost", 1)]
    [InlineData(3, "Ana", "ana@example.org", 9)]
    public void ValidacijaKorisnika(int id, string ime, string email, int uloga) =>
        Assert.Throws<ArgumentException>(() =>
            new Korisnik(id, ime, "Anić", email, (UlogaKorisnika)uloga));

    [Fact]
    public void KorisnickiIdIEmailMorajuBitiJedinstveni()
    {
        Assert.Throws<ArgumentException>(() =>
            korisnici.RegistrujKorisnika(1, "Ivo", "Ivić", "ivo@example.org"));
        Assert.Throws<ArgumentException>(() =>
            korisnici.RegistrujKorisnika(2, "Ivo", "Ivić", "ANA@example.org"));
        Assert.Throws<KeyNotFoundException>(() => korisnici.ObrisiKorisnika(9));
        Assert.Throws<ArgumentException>(() => korisnici.ObrisiKorisnika(0));
        Assert.Single(korisnici.PrikaziSveKorisnike());
    }

    [Fact]
    public void PosudbaBlokiraBrisanjeKorisnika()
    {
        posudbe.PosudiKnjigu(1, 1);
        Assert.Throws<InvalidOperationException>(() => korisnici.ObrisiKorisnika(1));
        posudbe.VratiKnjigu(1, 1);
        korisnici.ObrisiKorisnika(1);
        Assert.Null(korisnici.PronadjiKorisnika(1));
    }

    [Fact]
    public void PosudbaValidiraKorisnikaIKnjigu()
    {
        Assert.Throws<ArgumentException>(() => posudbe.PosudiKnjigu(0, 1));
        Assert.Throws<KeyNotFoundException>(() => posudbe.PosudiKnjigu(9, 1));
        Assert.Throws<KeyNotFoundException>(() => posudbe.PosudiKnjigu(1, 9));
        posudbe.PosudiKnjigu(1, 1);
        Assert.Throws<InvalidOperationException>(() => posudbe.PosudiKnjigu(1, 1));
        inventar.knjige[0].DostupnoPrimjeraka = 0;
        Assert.Throws<InvalidOperationException>(() => posudbe.PosudiKnjigu(1, 1));
        Assert.Single(posudbe.DajAktivnePosudbe());
    }

    [Fact]
    public void PovratRacunaZakasninuIVracaPrimjerak()
    {
        posudbe.CijenaPoDanu = 2;
        posudbe.PosudiKnjigu(1, 1);
        var posudba = Assert.Single(posudbe.DajSvePosudbe());
        posudba.RokVracanja = DateTime.Today.AddDays(-3);
        Assert.Equal(6m, posudbe.ObracunajZakasninu(posudba.Id));
        posudbe.VratiKnjigu(1, 1);
        Assert.Equal(6m, posudba.Zakasnina);
        Assert.True(posudba.Vracena);
        Assert.Equal(2, inventar.knjige[0].DostupnoPrimjeraka);
        Assert.Same(posudba, Assert.Single(posudbe.DajHistorijuKorisnika(1)));
        Assert.Empty(posudbe.DajAktivnePosudbe());
        Assert.Throws<InvalidOperationException>(() => posudbe.VratiKnjigu(1, 1));
        Assert.Throws<KeyNotFoundException>(() => posudbe.ObracunajZakasninu(9));
    }
}
