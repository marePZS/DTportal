using Microsoft.Data.Sqlite;
using DTportal.Models;

namespace DTportal.Data;

/// <summary>
/// Centralni pristup podacima (autentifikacija, prijave, monteri, izvori).
/// </summary>
public class DataService
{
    // ---------- Autentifikacija ----------
    public Korisnik? Prijava(string korisnickoIme, string lozinka)
    {
        using var c = Database.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT * FROM korisnik WHERE korisnicko_ime = @ki AND aktivan = 1";
        cmd.Parameters.AddWithValue("@ki", korisnickoIme);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        string hash = r.GetString(r.GetOrdinal("lozinka_hash"));
        string salt = r.GetString(r.GetOrdinal("salt"));
        if (!PasswordHasher.Verify(lozinka, hash, salt)) return null;

        return CitajKorisnika(r);
    }

    private static Korisnik CitajKorisnika(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("id")),
        KorisnickoIme = r.GetString(r.GetOrdinal("korisnicko_ime")),
        ImePrezime = r.GetString(r.GetOrdinal("ime_prezime")),
        Uloga = (Uloga)r.GetInt32(r.GetOrdinal("uloga")),
        Aktivan = r.GetInt32(r.GetOrdinal("aktivan")) == 1
    };

    public List<Korisnik> SviKorisnici()
    {
        var lista = new List<Korisnik>();
        using var c = Database.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT * FROM korisnik ORDER BY ime_prezime";
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(CitajKorisnika(r));
        return lista;
    }

    public bool KorisnickoImePostoji(string ki, int? osimId = null)
    {
        using var c = Database.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM korisnik WHERE korisnicko_ime=@ki AND (@id IS NULL OR id<>@id)";
        cmd.Parameters.AddWithValue("@ki", ki);
        cmd.Parameters.AddWithValue("@id", osimId.HasValue ? osimId.Value : (object)DBNull.Value);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public void DodajKorisnika(string ki, string lozinka, string ime, Uloga u)
    {
        var (hash, salt) = PasswordHasher.Hash(lozinka);
        using var c = Database.Open();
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

    public void IzmeniKorisnika(int id, string ime, Uloga u, bool aktivan, string? novaLozinka)
    {
        using var c = Database.Open();
        using var cmd = c.CreateCommand();
        if (string.IsNullOrEmpty(novaLozinka))
        {
            cmd.CommandText = "UPDATE korisnik SET ime_prezime=@ip, uloga=@u, aktivan=@a WHERE id=@id";
        }
        else
        {
            var (hash, salt) = PasswordHasher.Hash(novaLozinka);
            cmd.CommandText = "UPDATE korisnik SET ime_prezime=@ip, uloga=@u, aktivan=@a, lozinka_hash=@h, salt=@s WHERE id=@id";
            cmd.Parameters.AddWithValue("@h", hash);
            cmd.Parameters.AddWithValue("@s", salt);
        }
        cmd.Parameters.AddWithValue("@ip", ime);
        cmd.Parameters.AddWithValue("@u", (int)u);
        cmd.Parameters.AddWithValue("@a", aktivan ? 1 : 0);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public void ObrisiKorisnika(int id)
    {
        using var c = Database.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "DELETE FROM korisnik WHERE id=@id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    // ---------- Monteri ----------
    public List<Monter> SviMonteri()
    {
        var lista = new List<Monter>();
        using var c = Database.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT * FROM monter ORDER BY ime_prezime";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            lista.Add(new Monter
            {
                Id = r.GetInt32(0),
                ImePrezime = r.GetString(1),
                Telefon = r.IsDBNull(2) ? "" : r.GetString(2),
                Dostupan = r.GetInt32(3) == 1,
                NaTerenu = r.GetInt32(4) == 1
            });
        }
        return lista;
    }

    // ---------- Toplotni izvori ----------
    public List<ToplotniIzvor> SviIzvori()
    {
        var lista = new List<ToplotniIzvor>();
        using var c = Database.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT * FROM toplotni_izvor ORDER BY id";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            lista.Add(new ToplotniIzvor
            {
                Id = r.GetInt32(0),
                Naziv = r.GetString(1),
                PritisakPotisa = Str(r, 2),
                PritisakPovrata = Str(r, 3),
                TemperaturaPotisa = Str(r, 4),
                TemperaturaPovrata = Str(r, 5),
                TemperaturaTPV = Str(r, 6)
            });
        }
        return lista;
    }

    // ---------- Prijave ----------
    public List<Prijava> Prijave(TipPrijave? tip = null, StatusPrijave? status = null)
    {
        var lista = new List<Prijava>();
        using var c = Database.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = @"
            SELECT p.*, m.ime_prezime AS monter_ime
            FROM prijava p
            LEFT JOIN monter m ON m.id = p.monter_id
            WHERE (@tip IS NULL OR p.tip = @tip)
              AND (@st IS NULL OR p.status = @st)
            ORDER BY p.datum_prijema DESC";
        cmd.Parameters.AddWithValue("@tip", tip.HasValue ? (int)tip.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@st", status.HasValue ? (int)status.Value : DBNull.Value);
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(CitajPrijavu(r));
        return lista;
    }

    private static Prijava CitajPrijavu(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("id")),
        BrojPrijave = r.GetString(r.GetOrdinal("broj_prijave")),
        Tip = (TipPrijave)r.GetInt32(r.GetOrdinal("tip")),
        ImePrezime = StrN(r, "ime_prezime"),
        Adresa = StrN(r, "adresa"),
        Telefon = StrN(r, "telefon"),
        Email = StrN(r, "email"),
        Naslov = StrN(r, "naslov"),
        Tekst = StrN(r, "tekst"),
        Status = (StatusPrijave)r.GetInt32(r.GetOrdinal("status")),
        Kanal = (KanalPrijema)r.GetInt32(r.GetOrdinal("kanal")),
        MonterId = r.IsDBNull(r.GetOrdinal("monter_id")) ? null : r.GetInt32(r.GetOrdinal("monter_id")),
        MonterIme = StrN(r, "monter_ime"),
        InterniKomentar = StrN(r, "interni_komentar"),
        DatumPrijema = DateTime.Parse(r.GetString(r.GetOrdinal("datum_prijema")))
    };

    public int DodajPrijavu(Prijava p)
    {
        using var c = Database.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = @"INSERT INTO prijava
            (broj_prijave, tip, ime_prezime, adresa, telefon, email, naslov, tekst,
             status, kanal, monter_id, interni_komentar, datum_prijema)
            VALUES(@bp,@tip,@ip,@ad,@tel,@em,@nas,@tek,@st,@kan,@mid,@kom,@dat);
            SELECT last_insert_rowid();";
        string broj = "RKL-" + DateTime.Now.ToString("yyyyMMddHHmmss");
        cmd.Parameters.AddWithValue("@bp", broj);
        cmd.Parameters.AddWithValue("@tip", (int)p.Tip);
        cmd.Parameters.AddWithValue("@ip", p.ImePrezime);
        cmd.Parameters.AddWithValue("@ad", p.Adresa ?? "");
        cmd.Parameters.AddWithValue("@tel", p.Telefon ?? "");
        cmd.Parameters.AddWithValue("@em", p.Email ?? "");
        cmd.Parameters.AddWithValue("@nas", p.Naslov ?? "");
        cmd.Parameters.AddWithValue("@tek", p.Tekst ?? "");
        cmd.Parameters.AddWithValue("@st", (int)p.Status);
        cmd.Parameters.AddWithValue("@kan", (int)p.Kanal);
        cmd.Parameters.AddWithValue("@mid", p.MonterId.HasValue ? p.MonterId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@kom", p.InterniKomentar ?? "");
        cmd.Parameters.AddWithValue("@dat", DateTime.Now.ToString("o"));
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void DodeliMontera(int prijavaId, int monterId)
    {
        using var c = Database.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = @"UPDATE prijava
            SET monter_id=@m, status=@st, datum_dodele=@d WHERE id=@id";
        cmd.Parameters.AddWithValue("@m", monterId);
        cmd.Parameters.AddWithValue("@st", (int)StatusPrijave.Dodeljena);
        cmd.Parameters.AddWithValue("@d", DateTime.Now.ToString("o"));
        cmd.Parameters.AddWithValue("@id", prijavaId);
        cmd.ExecuteNonQuery();
    }

    public void PromeniStatus(int prijavaId, StatusPrijave status, string? komentar = null)
    {
        using var c = Database.Open();
        using var cmd = c.CreateCommand();
        if (komentar is null)
        {
            cmd.CommandText = "UPDATE prijava SET status=@st WHERE id=@id";
        }
        else
        {
            cmd.CommandText = "UPDATE prijava SET status=@st, interni_komentar=@k WHERE id=@id";
            cmd.Parameters.AddWithValue("@k", komentar);
        }
        cmd.Parameters.AddWithValue("@st", (int)status);
        cmd.Parameters.AddWithValue("@id", prijavaId);
        cmd.ExecuteNonQuery();
    }

    public void Obrisi(int prijavaId)
    {
        using var c = Database.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "DELETE FROM prijava WHERE id=@id";
        cmd.Parameters.AddWithValue("@id", prijavaId);
        cmd.ExecuteNonQuery();
    }

    // ---------- Statistika ----------
    public Dictionary<string, int> BrojPoStatusu()
    {
        var d = new Dictionary<string, int>();
        using var c = Database.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT status, COUNT(*) FROM prijava GROUP BY status";
        using var r = cmd.ExecuteReader();
        while (r.Read())
            d[((StatusPrijave)r.GetInt32(0)).Opis()] = r.GetInt32(1);
        return d;
    }

    // ---------- Imenik (kontakti klijenata iz prijava) ----------
    public List<ImenikStavka> Imenik()
    {
        var lista = new List<ImenikStavka>();
        using var c = Database.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = @"
            SELECT ime_prezime,
                   MAX(telefon) AS telefon,
                   MAX(email)   AS email,
                   MAX(adresa)  AS adresa,
                   COUNT(*)     AS broj
            FROM prijava
            GROUP BY LOWER(ime_prezime)
            ORDER BY ime_prezime";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            lista.Add(new ImenikStavka
            {
                ImePrezime = StrN(r, "ime_prezime"),
                Telefon = StrN(r, "telefon"),
                Email = StrN(r, "email"),
                Adresa = StrN(r, "adresa"),
                BrojPrijava = r.GetInt32(r.GetOrdinal("broj"))
            });
        }
        return lista;
    }

    // ---------- Vesti ----------
    public List<Vest> SveVesti()
    {
        var lista = new List<Vest>();
        using var c = Database.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT * FROM vest ORDER BY datum DESC";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            lista.Add(new Vest
            {
                Id = r.GetInt32(r.GetOrdinal("id")),
                Naslov = StrN(r, "naslov"),
                Tekst = StrN(r, "tekst"),
                Autor = StrN(r, "autor"),
                Datum = DateTime.Parse(r.GetString(r.GetOrdinal("datum")))
            });
        }
        return lista;
    }

    public void DodajVest(string naslov, string tekst, string autor)
    {
        using var c = Database.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "INSERT INTO vest(naslov, tekst, autor, datum) VALUES(@n,@t,@a,@d)";
        cmd.Parameters.AddWithValue("@n", naslov);
        cmd.Parameters.AddWithValue("@t", tekst);
        cmd.Parameters.AddWithValue("@a", autor);
        cmd.Parameters.AddWithValue("@d", DateTime.Now.ToString("o"));
        cmd.ExecuteNonQuery();
    }

    private static string Str(SqliteDataReader r, int i) => r.IsDBNull(i) ? "" : r.GetString(i);
    private static string StrN(SqliteDataReader r, string col)
    {
        int i = r.GetOrdinal(col);
        return r.IsDBNull(i) ? "" : r.GetString(i);
    }
}
