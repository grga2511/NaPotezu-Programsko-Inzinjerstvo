namespace NaPotezu.Web.Models;

public static class Uloge
{
    public const string Korisnik = "Korisnik";
    public const string Moderator = "Moderator";
    public const string Administrator = "Administrator";
    public const string Moderacija = Administrator + "," + Moderator;
}
