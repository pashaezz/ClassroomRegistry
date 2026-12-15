namespace ClassroomRegistry.Domain;

public sealed class Classroom
{
    private Classroom() { }

    public Classroom(string building, string number, string? name, int capacity)
    {
        Id = Guid.NewGuid();
        Update(building, number, name, capacity);
    }

    public Guid Id { get; private set; }
    public string Building { get; private set; } = null!;
    public string Number { get; private set; } = null!;
    public string? Name { get; private set; }
    public int Capacity { get; private set; }
    public IReadOnlyCollection<Asset> Assets => assets.AsReadOnly();
    public IReadOnlyCollection<Installation> Installations => installations.AsReadOnly();
    private readonly List<Asset> assets = [];
    private readonly List<Installation> installations = [];

    public void Update(string building, string number, string? name, int capacity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(building);
        ArgumentException.ThrowIfNullOrWhiteSpace(number);
        ArgumentOutOfRangeException.ThrowIfNegative(capacity);

        Building = building.Trim();
        Number = number.Trim();
        Name = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
        Capacity = capacity;
    }
}
