namespace DTportal.Models;

public enum Uloga
{
    Administrator,
    Dispecer,
    Majstor,
    Klijent
}

public enum TipPrijave
{
    Reklamacija,
    Pitanje,
    Primedba,
    Pohvala,
    Prijava,
    Zahtev
}

public enum StatusPrijave
{
    Nova,
    Dodeljena,
    URealizaciji,
    NaCekanju,
    Zavrsena,
    Arhivirana
}

public enum KanalPrijema
{
    Portal,
    Telefon,
    Email,
    SMS
}

public static class EnumHelper
{
    public static string Opis(this StatusPrijave s) => s switch
    {
        StatusPrijave.Nova => "Nova",
        StatusPrijave.Dodeljena => "Dodeljena",
        StatusPrijave.URealizaciji => "U realizaciji",
        StatusPrijave.NaCekanju => "Na čekanju",
        StatusPrijave.Zavrsena => "Završena",
        StatusPrijave.Arhivirana => "Arhivirana",
        _ => s.ToString()
    };

    public static string Opis(this Uloga u) => u switch
    {
        Uloga.Administrator => "Administrator",
        Uloga.Dispecer => "Dispečer",
        Uloga.Majstor => "Majstor",
        Uloga.Klijent => "Klijent",
        _ => u.ToString()
    };

    // Boja kojom se vizuelno označava uloga prijavljenog korisnika
    public static string BojaHex(this Uloga u) => u switch
    {
        Uloga.Administrator => "#C62828", // crvena
        Uloga.Dispecer => "#6C3FC9",      // ljubičasta (brend)
        Uloga.Majstor => "#EF6C00",       // narandžasta
        Uloga.Klijent => "#2E7D32",       // zelena
        _ => "#555555"
    };

    public static string Opis(this TipPrijave t) => t switch
    {
        TipPrijave.Reklamacija => "Reklamacija",
        TipPrijave.Pitanje => "Pitanje",
        TipPrijave.Primedba => "Primedba",
        TipPrijave.Pohvala => "Pohvala",
        TipPrijave.Prijava => "Prijava",
        TipPrijave.Zahtev => "Zahtev",
        _ => t.ToString()
    };
}
