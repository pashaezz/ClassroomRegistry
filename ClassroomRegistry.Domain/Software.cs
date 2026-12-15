namespace ClassroomRegistry.Domain;

public sealed class Software
{
    private Software() { }

    public Software(string name, string version, string? publisher)
    {
        Id = Guid.NewGuid();
        Update(name, version, publisher);
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Version { get; private set; } = null!;
    public string? Publisher { get; private set; }
    public IReadOnlyCollection<Installation> Installations => installations.AsReadOnly();
    private readonly List<Installation> installations = [];

    public void Update(string name, string version, string? publisher)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(version);

        Name = name.Trim();
        Version = version.Trim();
        Publisher = string.IsNullOrWhiteSpace(publisher) ? null : publisher.Trim();
    }
}
