namespace OOPLatwy;

public class Bohater
{
    private string Imie { get; set; }
    private string Klasa { get; set; }
    private int Poziom { get; set; }
    private int PunktyZycia { get; set; }
    public static readonly string[] DostepneKlasy = { "Wojownik", "Mag", "Łucznik", "Kapłan" };

    public Bohater(string imie, string klasa, int poziom, int punktyZycia)
    {
        Imie = imie;
        Klasa = klasa;
        Poziom = poziom;
        PunktyZycia = punktyZycia;

        if (!CzyImiePoprawne())
            throw new Exception("Imie jest niepoprawne!");
        if (!CzyKlasaPoprawna())
            throw new Exception("Klasa jest niepoprawna!");
        if (!CzyPoziomPoprawny())
            throw new Exception("Poziom jest niepoprawny!");
    }

    public bool CzyImiePoprawne()
    {
        if (String.IsNullOrEmpty(Imie.Trim()) || Imie.Length >= 30)
            return false;
        return true;
    }

    public bool CzyKlasaPoprawna()
    {
        if (DostepneKlasy.Contains(Klasa.Trim()))
            return true;
        return false;
    }

    public bool CzyPoziomPoprawny()
    {
        if (Poziom >= 1 && Poziom <= 100)
            return true;
        return false;
    }

    public void Wypisz()
    {
        Console.WriteLine($"Imię: {Imie}, Klasa: {Klasa}, Poziom: {Poziom}, Punkty Życia: {PunktyZycia}");
    }

    public void Ulecz(int ile)
    {
        if (PunktyZycia + ile > 1000)
            PunktyZycia = 1000;
        else
            PunktyZycia += ile;
    }

    public void Uszkodz(int ile)
    {
        if (PunktyZycia - ile < 0)
            PunktyZycia = 0;
        else
            PunktyZycia -= ile;
    }
}