using System.IO;
using Microsoft.Data.Sqlite;
using DTportal.Models;

namespace DTportal.Data;

/// <summary>
/// Pravi i inicijalizuje SQLite bazu (dtportal.db) u folderu aplikacije.
/// </summary>
public static class Database
{
    public static string PutanjaBaze { get; } =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dtportal.db");

    public static string ConnectionString => $"Data Source={PutanjaBaze}";

    public static SqliteConnection Open()
    {
        var c = new SqliteConnection(ConnectionString);
        c.Open();
        using var pragma = c.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = ON;";
        pragma.ExecuteNonQuery();
        return c;
    }

    public static void Init()
    {
        bool nova = !File.Exists(PutanjaBaze);
        using var c = Open();
        Kreiraj(c);
        if (nova) Seed(c);
    }

    private static void Kreiraj(SqliteConnection c)
    {
        using var cmd = c.CreateCommand();
        cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS korisnik (
    id              INTEGER PRIMARY KEY AUTOINCREMENT,
    korisnicko_ime  TEXT NOT NULL UNIQUE,
    lozinka_hash    TEXT NOT NULL,
    salt            TEXT NOT NULL,
    ime_prezime     TEXT NOT NULL,
    uloga           INTEGER NOT NULL,
    aktivan         INTEGER NOT NULL DEFAULT 1,
    datum_reg       TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS monter (
    id          INTEGER PRIMARY KEY AUTOINCREMENT,
    ime_prezime TEXT NOT NULL,
    telefon     TEXT,
    dostupan    INTEGER NOT NULL DEFAULT 1,
    na_terenu   INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS toplotni_izvor (
    id                  INTEGER PRIMARY KEY AUTOINCREMENT,
    naziv               TEXT NOT NULL,
    pritisak_potisa     TEXT,
    pritisak_povrata    TEXT,
    temp_potisa         TEXT,
    temp_povrata        TEXT,
    temp_tpv            TEXT
);

CREATE TABLE IF NOT EXISTS prijava (
    id                  INTEGER PRIMARY KEY AUTOINCREMENT,
    broj_prijave        TEXT NOT NULL,
    tip                 INTEGER NOT NULL,
    ime_prezime         TEXT NOT NULL,
    adresa              TEXT,
    telefon             TEXT,
    email               TEXT,
    naslov              TEXT,
    tekst               TEXT,
    status              INTEGER NOT NULL DEFAULT 0,
    kanal               INTEGER NOT NULL DEFAULT 0,
    monter_id           INTEGER,
    interni_komentar    TEXT,
    datum_prijema       TEXT NOT NULL,
    datum_dodele        TEXT,
    datum_arhiviranja   TEXT,
    FOREIGN KEY (monter_id) REFERENCES monter(id)
);

CREATE TABLE IF NOT EXISTS vest (
    id      INTEGER PRIMARY KEY AUTOINCREMENT,
    naslov  TEXT NOT NULL,
    tekst   TEXT NOT NULL,
    autor   TEXT NOT NULL,
    datum   TEXT NOT NULL
);";
        cmd.ExecuteNonQuery();
    }

    private static void Seed(SqliteConnection c)
    {
        // Korisnici sistema
        // Administrator
        DodajKorisnika(c, "admin", "admin123", "Administrator Sistema", Uloga.Administrator);

        // Dispečeri
        DodajKorisnika(c, "marko.markovic", "marko123", "Marko Marković", Uloga.Dispecer);
        DodajKorisnika(c, "ana.anic", "ana123", "Ana Anić", Uloga.Dispecer);

        // Majstori (usklađeni sa listom montera ispod)
        DodajKorisnika(c, "petar.majstorovic", "petar123", "Petar Majstorović", Uloga.Majstor);
        DodajKorisnika(c, "nikola.kovacevic", "nikola123", "Nikola Kovačević", Uloga.Majstor);
        DodajKorisnika(c, "ivan.markovic", "ivan123", "Ivan Marković", Uloga.Majstor);
        DodajKorisnika(c, "stefan.djordjevic", "stefan123", "Stefan Đorđević", Uloga.Majstor);

        // Klijenti
        DodajKorisnika(c, "jovan.jovanovic", "jovan123", "Jovan Jovanović", Uloga.Klijent);
        DodajKorisnika(c, "milica.petrovic", "milica123", "Milica Petrović", Uloga.Klijent);
        DodajKorisnika(c, "dejan.nikolic", "dejan123", "Dejan Nikolić", Uloga.Klijent);

        // Monteri
        foreach (var m in new[]
        {
            ("Petar Majstorović", "061/111-2222"),
            ("Nikola Kovačević", "062/333-4444"),
            ("Ivan Marković", "063/555-6666"),
            ("Stefan Đorđević", "064/777-8888")
        })
        {
            using var cmd = c.CreateCommand();
            cmd.CommandText = "INSERT INTO monter(ime_prezime, telefon, dostupan, na_terenu) VALUES(@i,@t,1,0)";
            cmd.Parameters.AddWithValue("@i", m.Item1);
            cmd.Parameters.AddWithValue("@t", m.Item2);
            cmd.ExecuteNonQuery();
        }

        // Toplotni izvori (kao na screenshotu)
        var toplane = new[]
        {
            ("Toplana Istok",        "8.0 bar", "3.0 bar", "80C", "45C", "/"),
            ("Toplana Sever",        "8.0 bar", "3.0 bar", "80C", "45C", "/"),
            ("Toplana Petrovaradin", "8.0 bar", "3.0 bar", "80C", "45",  "/"),
            ("Toplana Karlovci",     "8.0 bar", "3.0 bar", "80C", "45",  "/"),
            ("Toplana Zapad",        "8.0 bar", "3.0 bar", "80C", "45",  "80"),
            ("Toplana Jug",          "8.0 bar", "3.0 bar", "80C", "45",  "80"),
            ("Toplana Majevica",     "8.0 bar", "3.0 bar", "80C", "45",  "80"),
        };
        foreach (var t in toplane)
        {
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"INSERT INTO toplotni_izvor
                (naziv, pritisak_potisa, pritisak_povrata, temp_potisa, temp_povrata, temp_tpv)
                VALUES(@n,@pp,@pv,@tp,@tv,@tpv)";
            cmd.Parameters.AddWithValue("@n", t.Item1);
            cmd.Parameters.AddWithValue("@pp", t.Item2);
            cmd.Parameters.AddWithValue("@pv", t.Item3);
            cmd.Parameters.AddWithValue("@tp", t.Item4);
            cmd.Parameters.AddWithValue("@tv", t.Item5);
            cmd.Parameters.AddWithValue("@tpv", t.Item6);
            cmd.ExecuteNonQuery();
        }

        // Par demo prijava
        var ds = new DataService();
        ds.DodajPrijavu(new Prijava
        {
            Tip = TipPrijave.Reklamacija,
            ImePrezime = "Jovan Jovanović",
            Adresa = "Bulevar oslobođenja 12, Novi Sad",
            Telefon = "060/123-4567",
            Email = "jovan@example.com",
            Naslov = "Nema grejanja u stanu",
            Tekst = "Radijatori su hladni već dva dana, molim hitnu intervenciju.",
            Kanal = KanalPrijema.Portal
        });
        ds.DodajPrijavu(new Prijava
        {
            Tip = TipPrijave.Pitanje,
            ImePrezime = "Ana Anić",
            Adresa = "Liman 2, Novi Sad",
            Telefon = "061/987-6543",
            Email = "ana@example.com",
            Naslov = "Kada počinje grejna sezona?",
            Tekst = "Interesuje me datum početka isporuke toplotne energije.",
            Kanal = KanalPrijema.Email
        });
        ds.DodajPrijavu(new Prijava
        {
            Tip = TipPrijave.Reklamacija,
            ImePrezime = "Milica Petrović",
            Adresa = "Cara Dušana 45, Novi Sad",
            Telefon = "062/222-3344",
            Email = "milica.petrovic@example.com",
            Naslov = "Slab pritisak tople vode",
            Tekst = "Topla voda jedva curi u prepodnevnim satima.",
            Kanal = KanalPrijema.Telefon
        });
        ds.DodajPrijavu(new Prijava
        {
            Tip = TipPrijave.Pohvala,
            ImePrezime = "Dejan Nikolić",
            Adresa = "Futoška 88, Novi Sad",
            Telefon = "063/444-5566",
            Email = "dejan.nikolic@example.com",
            Naslov = "Brza intervencija ekipe",
            Tekst = "Pohvala monterima koji su isti dan rešili kvar. Svaka čast!",
            Kanal = KanalPrijema.Portal
        });

        // Vesti i obaveštenja
        DodajVest(c, "Početak grejne sezone",
            "Isporuka toplotne energije počinje 15. oktobra. Grejanje se uključuje kada " +
            "spoljna temperatura tri dana uzastopno bude ispod 12°C.",
            "Administrator Sistema", DateTime.Now.AddDays(-12));
        DodajVest(c, "Planirani remont — Toplana Istok",
            "Zbog redovnog godišnjeg remonta, isporuka tople vode na području Toplane Istok " +
            "biće obustavljena 20.07. u periodu od 08 do 16h. Hvala na razumevanju.",
            "Marko Marković", DateTime.Now.AddDays(-5));
        DodajVest(c, "Nove kontakt linije dispečerskog centra",
            "Od ovog meseca prijave kvarova možete prijaviti i putem portala 24/7, " +
            "pored postojećih telefonskih linija dispečerskog centra.",
            "Ana Anić", DateTime.Now.AddDays(-1));
    }

    private static void DodajVest(SqliteConnection c, string naslov, string tekst, string autor, DateTime datum)
    {
        using var cmd = c.CreateCommand();
        cmd.CommandText = "INSERT INTO vest(naslov, tekst, autor, datum) VALUES(@n,@t,@a,@d)";
        cmd.Parameters.AddWithValue("@n", naslov);
        cmd.Parameters.AddWithValue("@t", tekst);
        cmd.Parameters.AddWithValue("@a", autor);
        cmd.Parameters.AddWithValue("@d", datum.ToString("o"));
        cmd.ExecuteNonQuery();
    }

    private static void DodajKorisnika(SqliteConnection c, string ki, string loz, string ime, Uloga u)
    {
        var (hash, salt) = PasswordHasher.Hash(loz);
        using var cmd = c.CreateCommand();
        cmd.CommandText = @"INSERT INTO korisnik
            (korisnicko_ime, lozinka_hash, salt, ime_prezime, uloga, aktivan, datum_reg)
            VALUES(@ki,@h,@s,@ip,@u,1,@d)";
        cmd.Parameters.AddWithValue("@ki", ki);
        cmd.Parameters.AddWithValue("@h", hash);
        cmd.Parameters.AddWithValue("@s", salt);
        cmd.Parameters.AddWithValue("@ip", ime);
        cmd.Parameters.AddWithValue("@u", (int)u);
        cmd.Parameters.AddWithValue("@d", DateTime.Now.ToString("o"));
        cmd.ExecuteNonQuery();
    }
}
