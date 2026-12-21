using System.Net;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;

namespace NaPotezu.AdministracijaTestovi.Pomoc;

public static class WebObrazac
{
    public static async Task<IDocument> Stranica(HttpClient client, string putanja)
    {
        var odgovor = await client.GetAsync(putanja);
        Assert.Equal(HttpStatusCode.OK, odgovor.StatusCode);
        Assert.Equal("text/html", odgovor.Content.Headers.ContentType?.MediaType);
        return new HtmlParser().ParseDocument(await odgovor.Content.ReadAsStringAsync());
    }

    public static async Task<HttpResponseMessage> Posalji(HttpClient client, string stranica, string cilj,
        params (string Naziv, string Vrijednost)[] polja)
    {
        var html = await Stranica(client, stranica);
        string token = html.QuerySelector("input[name='__RequestVerificationToken']")!.GetAttribute("value")!;
        var sadrzaj = polja.Select(p => new KeyValuePair<string, string>(p.Naziv, p.Vrijednost)).ToList();
        sadrzaj.Add(new("__RequestVerificationToken", token));
        return await client.PostAsync(cilj, new FormUrlEncodedContent(sadrzaj));
    }

    public static void Zabrana(HttpResponseMessage odgovor)
    {
        Assert.Equal(HttpStatusCode.Redirect, odgovor.StatusCode);
        Assert.StartsWith("http://localhost/Account/AccessDenied", odgovor.Headers.Location?.ToString());
    }
}
