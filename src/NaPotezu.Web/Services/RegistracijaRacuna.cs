using NaPotezu.Web.Data;
using NaPotezu.Web.Data.Pretraga;
using NaPotezu.Web.Services.Pravila;

namespace NaPotezu.Web.Services;
// D: ovdje povezujemo sučelja s konkretnim implementacijama koje će poslovni servisi koristiti.
public static class RegistracijaRacuna
{
    public static void Dodaj(IServiceCollection services)
    {
        // D: konkretno spremište povezujemo sa sučeljima izvan poslovnih servisa.
        services.AddScoped<ICitanjeKorisnika, KorisniciBaza>();
        services.AddScoped<ISpremanjeKorisnika, KorisniciBaza>();
        services.AddScoped<IBrisanjeKorisnika, KorisniciBaza>();

        services.AddScoped<ProfilService>();
        services.AddScoped<PromjenaLozinkeService>();
        services.AddScoped<BrisanjeRacunaService>();

        // O: novo pravilo uključujemo dodavanjem još jedne registracije.
        services.AddScoped<PraviloLozinke, PraviloDuljine>();
        services.AddScoped<PraviloLozinke, PraviloSlovaIBroja>();
        services.AddScoped<ProvjeraLozinke>();

        services.AddScoped<IDodavanjeKorisnika, KorisniciBaza>();
        services.AddScoped<RegistracijaService>();

        // Pretraga korisnika ima vlastito spremište, pa KorisniciBaza ostaje nepromijenjena.
        services.AddScoped<IPretragaKorisnika, PretragaKorisnikaBaza>();
        services.AddScoped<PretragaKorisnikaService>();

        // O: pretragu po novom podatku uključujemo dodavanjem još jedne registracije.
        services.AddScoped<PoljePretrage, PoljeImena>();
        services.AddScoped<PoljePretrage, PoljeEmaila>();

        // O: novo pravilo upita uključujemo dodavanjem još jedne registracije.
        services.AddScoped<PraviloPretrage, PraviloDuljineUpita>();
        services.AddScoped<ProvjeraUpita>();
    }
}
