using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace NaPotezu.DogadajiTestovi.Pomoc;

public class TestnaSesija : ISession
{
    private readonly Dictionary<string, byte[]> _podaci = new();

    public bool IsAvailable => true;
    public string Id => "testna-sesija";
    public IEnumerable<string> Keys => _podaci.Keys;

    public void Clear() => _podaci.Clear();
    public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    public void Remove(string key) => _podaci.Remove(key);
    public void Set(string key, byte[] value) => _podaci[key] = value;
    public bool TryGetValue(string key, [NotNullWhen(true)] out byte[]? value) => _podaci.TryGetValue(key, out value);

    public List<int>? Prijave()
    {
        var podaci = this.GetString("Prijave");
        return podaci == null ? null : JsonSerializer.Deserialize<List<int>>(podaci);
    }

    public void PostaviPrijave(params int[] prijave)
    {
        this.SetString("Prijave", JsonSerializer.Serialize(prijave.ToList()));
    }
}
