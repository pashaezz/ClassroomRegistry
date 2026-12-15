namespace ClassroomRegistry.Domain;

public enum AssetCategory { Equipment = 1, Furniture }
public enum AssetCondition { Serviceable = 1, NeedsRepair, Unusable }

public sealed class Asset
{
    private Asset() { }

    public Asset(Guid classroomId, string inventoryNumber, string name, AssetCategory category, AssetCondition condition)
    {
        Id = Guid.NewGuid();
        Update(classroomId, inventoryNumber, name, category, condition);
    }

    public Guid Id { get; private set; }
    public Guid ClassroomId { get; private set; }
    public string InventoryNumber { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public AssetCategory Category { get; private set; }
    public AssetCondition Condition { get; private set; }
    public Classroom Classroom { get; private set; } = null!;

    public void Update(Guid classroomId, string inventoryNumber, string name, AssetCategory category, AssetCondition condition)
    {
        if (classroomId == Guid.Empty)
        {
            throw new ArgumentException("Укажите аудиторию.", nameof(classroomId));
        }
        ArgumentException.ThrowIfNullOrWhiteSpace(inventoryNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (!Enum.IsDefined(category))
        {
            throw new ArgumentOutOfRangeException(nameof(category));
        }
        if (!Enum.IsDefined(condition))
        {
            throw new ArgumentOutOfRangeException(nameof(condition));
        }

        ClassroomId = classroomId;
        InventoryNumber = inventoryNumber.Trim();
        Name = name.Trim();
        Category = category;
        Condition = condition;
    }
}
