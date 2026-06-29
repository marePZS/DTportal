namespace DTportal.Models;

public class Korisnik
{
    public int Id { get; set; }
    public string KorisnickoIme { get; set; } = "";
    public string LozinkaHash { get; set; } = "";
    public string Salt { get; set; } = "";
    public string ImePrezime { get; set; } = "";
    public Uloga Uloga { get; set; }
    public bool Aktivan { get; set; } = true;
    public DateTime DatumRegistracije { get; set; } = DateTime.Now;

    public string UlogaOpis => Uloga.Opis();
}

public class Monter
{
    public int Id { get; set; }
    public string ImePrezime { get; set; } = "";
    public string Telefon { get; set; } = "";
    public bool Dostupan { get; set; } = true;
    public bool NaTerenu { get; set; } = false;
}

public class ToplotniIzvor
{
    public int Id { get; set; }
    public string Naziv { get; set; } = "";
    public string PritisakPotisa { get; set; } = "";
    public string PritisakPovrata { get; set; } = "";
    public string TemperaturaPotisa { get; set; } = "";
    public string TemperaturaPovrata { get; set; } = "";
    public string TemperaturaTPV { get; set; } = "";
}

public class Prijava
{
    public int Id { get; set; }
    public string BrojPrijave { get; set; } = "";
    public TipPrijave Tip { get; set; }
    public string ImePrezime { get; set; } = "";
    public string Adresa { get; set; } = "";
    public string Telefon { get; set; } = "";
    public string Email { get; set; } = "";
    public string Naslov { get; set; } = "";
    public string Tekst { get; set; } = "";
    public StatusPrijave Status { get; set; } = StatusPrijave.Nova;
    public KanalPrijema Kanal { get; set; } = KanalPrijema.Portal;
    public int? MonterId { get; set; }
    public string MonterIme { get; set; } = "";
    public string InterniKomentar { get; set; } = "";
    public DateTime DatumPrijema { get; set; } = DateTime.Now;
    public DateTime? DatumDodele { get; set; }
    public DateTime? DatumArhiviranja { get; set; }

    // Pomoćna polja za prikaz u tabeli
    public string StatusOpis => Status.Opis();
    public string DatumPrikaz => DatumPrijema.ToString("dd.MM.yyyy HH:mm");
}

public class Vest
{
    public int Id { get; set; }
    public string Naslov { get; set; } = "";
    public string Tekst { get; set; } = "";
    public string Autor { get; set; } = "";
    public DateTime Datum { get; set; } = DateTime.Now;

    public string DatumPrikaz => Datum.ToString("dd.MM.yyyy HH:mm");
}

// Stavka imenika (kontakt izveden iz prijava klijenata)
public class ImenikStavka
{
    public string ImePrezime { get; set; } = "";
    public string Telefon { get; set; } = "";
    public string Email { get; set; } = "";
    public string Adresa { get; set; } = "";
    public int BrojPrijava { get; set; }
}
