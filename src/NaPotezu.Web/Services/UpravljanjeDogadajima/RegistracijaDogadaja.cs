using Microsoft.Extensions.DependencyInjection.Extensions;
using NaPotezu.Web.Data;

namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public static class RegistracijaDogadaja
{
    public static void Dodaj(IServiceCollection services)
    {
        services.AddScoped<SpremisteDogadaja>();
        services.AddScoped<ICitanjeDogadaja>(s => s.GetRequiredService<SpremisteDogadaja>());
        services.AddScoped<ISpremanjeDogadaja>(s => s.GetRequiredService<SpremisteDogadaja>());

        services.AddScoped<PraviloDogadaja, PraviloKapaciteta>();
        services.AddScoped<ProvjeraDogadaja>();
        services.AddScoped<PrikazDogadaja>();

        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<IUpravljanjeDogadajima, UpravljanjeDogadajimaService>();

        services.AddScoped<SpremisteSudionika>();
        services.AddScoped<ICitanjeSudionika>(s => s.GetRequiredService<SpremisteSudionika>());
        services.AddScoped<ISpremanjeSudionika>(s => s.GetRequiredService<SpremisteSudionika>());
        services.AddScoped<ICitanjePrijatelja, PrijateljiIzGrupa>();

        services.AddScoped<PraviloPozivanja, PraviloAktivnogKorisnika>();
        services.AddScoped<PraviloPozivanja, PraviloPrijatelja>();
        services.AddScoped<PraviloPozivanja, PraviloPostojecegSudionika>();
        services.AddScoped<PraviloPozivanja, PraviloSlobodnogMjesta>();
        services.AddScoped<ProvjeraPozivanja>();

        services.AddScoped<ISinkronizacijaPrijava, SinkronizacijaPrijava>();
        services.AddScoped<IUpravljanjeSudionicima, UpravljanjeSudionicimaService>();
    }
}
