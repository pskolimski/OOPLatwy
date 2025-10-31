namespace OOPZadanie1.Tests;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void TworzyObiektBohater_Test()
    {
        var imie = "Aragorn";
        var klasa = "Wojownik";
        var poziom = 50;
        var punktyZycia = 80;

        var bohater = new OOPLatwy.Bohater(imie, klasa, poziom, punktyZycia);

        Assert.IsNotNull(bohater);
    }

    [TestMethod]
    [DataRow("", "Wojownik", 50, 80)]
    [DataRow("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa", "Wojownik", 50, 80)]
    [DataRow("Aragorn", "NieznanaKlasa", 50, 80)]
    [DataRow("Aragorn", "Strażak", 0, 80)]
    public void SprawdzaWalidacjeKonstruktora_Test(string imie, string klasa, int poziom, int punktyZycia)
    {
       Assert.ThrowsException<Exception>(() =>
       {
           var bohater = new OOPLatwy.Bohater(imie, klasa, poziom, punktyZycia);
       });
    }

    [TestMethod]
    public void UleczUszkodz_Test()
    {
        var bohater = new OOPLatwy.Bohater("Legolas", "Łucznik", 45, 60);
    }
}