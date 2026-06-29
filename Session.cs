using DTportal.Models;

namespace DTportal;

public static class Session
{
    public static Korisnik? Korisnik { get; set; }
    public static bool JeUlogovan => Korisnik is not null;
}
