using System.Net;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;

namespace NaPotezu.DogadajiTestovi.Pomoc;

public static class WebObrazac
{
    public static async Task<IDocument> Stranica(HttpClient client, string putanja)
    {
        var odgovor = await client.GetAsync(putanja);
        Assert.Equal(HttpStatusCode.OK, odgovor.StatusCode);
        Assert.Equal("text/html", odgovor.Content.Headers.ContentType?.MediaType);
        return new HtmlParser().ParseDocument(await odgovor.Content.ReadAsStringAsync());
    }

    public static async Task<IDocument> Dokument(HttpResponseMessage odgovor)
    {
        Assert.Equal(HttpStatusCode.OK, odgovor.StatusCode);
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

    public static async Task<IDocument> Radnja(HttpClient client, int dogadajId, string radnja,
        params (string Naziv, string Vrijednost)[] polja)
    {
        string detalji = "/Events/Details/" + dogadajId;
        var odgovor = await Posalji(client, detalji, "/Events/" + radnja + "/" + dogadajId, polja);
        Assert.Equal(HttpStatusCode.Redirect, odgovor.StatusCode);
        return await Stranica(client, odgovor.Headers.Location!.ToString());
    }

    public static string Tekst(IDocument html, string selektor)
    {
        var element = html.QuerySelector(selektor);
        return element == null ? "" : string.Join(" ", element.TextContent.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }

    public static string Poruka(IDocument html) => Tekst(html, "p.message");

    public static string BrojIgraca(IDocument html) => Tekst(html, "#player-count");
}
