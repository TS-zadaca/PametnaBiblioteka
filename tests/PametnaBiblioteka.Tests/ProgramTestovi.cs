namespace PametnaBiblioteka.Tests;

public class ProgramTestovi
{
    [Fact]
    public void MeniPovezujePosudbuPretraguHistorijuIPodsjetnike()
    {
        string izlaz = PokreniMeni(
            "7", "1", "9", "1", "5", "99", "1", "1", "Ana", "Anić",
            "ana@example.org", "2", "2", "3", "1", "Dina", "Frank Herbert",
            "SF", "1", "4", "dina", "9", "1", "5", "1", "1", "7", "1",
            "8", "6", "1", "1", "99", "3", "x", "0");

        Assert.Contains("Korisnik nema historiju", izlaz);
        Assert.Contains("Korisnik ne postoji", izlaz);
        Assert.Contains("ana@example.org", izlaz);
        Assert.Contains("Dina - Frank Herbert", izlaz);
        Assert.Contains("Sanduce je prazno", izlaz);
        Assert.Contains("Posudba #1", izlaz);
        Assert.Contains("Poslano poruka: 0", izlaz);
        Assert.Contains("Knjiga je uspjesno vracena", izlaz);
        Assert.Contains("Nepoznata opcija", izlaz);
        Assert.Contains("Greska:", izlaz);
    }

    [Fact]
    public void MeniZavrsavaNaKrajuUlaza() =>
        Assert.Contains("PAMETNA BIBLIOTEKA", PokreniMeni());

    private static string PokreniMeni(params string[] unos)
    {
        var prethodniUlaz = Console.In;
        var prethodniIzlaz = Console.Out;
        using var ulaz = new StringReader(string.Join("\n", unos));
        using var izlaz = new StringWriter();
        try
        {
            Console.SetIn(ulaz);
            Console.SetOut(izlaz);
            Program.Main(Array.Empty<string>());
            return izlaz.ToString();
        }
        finally
        {
            Console.SetIn(prethodniUlaz);
            Console.SetOut(prethodniIzlaz);
        }
    }
}
