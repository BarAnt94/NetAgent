using NetAgent;
namespace NetAgent.Tests;
/// <summary>Tests de recette : dotnet test NetAgent.Tests</summary>
public class OutilsTests : IDisposable
{
    public OutilsTests()
    {
        Config.BaseSqlite = "test.db";
        Reinitialiser();
    }
    public void Dispose() => Reinitialiser();
    private static void Reinitialiser()
    {
        Outils.Ssid = null;
        Outils.Scenario = "initial";
        File.Delete("test.db");
    }
    //private static void Connecter() =>
    //Assert.True((bool)Outils.ConnecterWifi("LAB-NetAgent", "Simulation-2026!")["ok"]!);
    //[Fact]
    //public void SsidInterdit() =>
    //Assert.NotNull(Outils.ConnecterWifi("Voisin-Box", "inconnu")["erreur"]);
    //[Fact]
    //public void MauvaisMotDePasse() =>
    //Assert.NotNull(Outils.ConnecterWifi("LAB-NetAgent", "x")["erreur"]);
    //[Fact]
    //public void ScanSansConnexion() =>
    //Assert.NotNull(Outils.ScannerReseau("192.168.50.0/24")["erreur"]);
    //[Fact]
    //public void ScanAutorise()
    //{
    //    Connecter();
    //    Assert.Equal(7, Outils.ScannerReseau("192.168.50.0/24").AsArray().Count);
    //}
    //[Theory]
    //[InlineData("192.168.1.0/24")]
    //[InlineData("0.0.0.0/0")]
    //[InlineData("abc")]
    //public void PlageInterditeOuInvalide(string cidr)
    //{
    //    Connecter();
    //    Assert.NotNull(Outils.ScannerReseau(cidr)["erreur"]);
    //}
    //[Theory]
    //[InlineData("02:ff:99:00:00:66", "Inconnu")]
    //[InlineData("02:aa:01:00:00:01", "RouteurFictif")]
    //public void Fabricant(string mac, string attendu) =>
    //Assert.Equal(attendu, (string?)Outils.IdentifierFabricant(mac)["fabricant"]);
    //[Fact]
    //public void Comparaison()
    //{
    //    Connecter();
    //    Outils.ComparerInventaire();
    //    Outils.Scenario = "apres";
    //    var resultat = Outils.ComparerInventaire();
    //    Assert.Equal(2, resultat["nouveaux"]!.AsArray().Count);
    //    Assert.Single(resultat["disparus"]!.AsArray());
    //}
}
