using System.ComponentModel.DataAnnotations;

namespace ClassroomRegistry.Domain.Contracts;

public sealed record ClassroomInput(
    [Required, StringLength(30)] string Building,
    [Required, StringLength(20)] string Number,
    [StringLength(140)] string? Name,
    [Range(0, int.MaxValue)] int Capacity);

public sealed record AssetInput(
    Guid ClassroomId,
    [Required, StringLength(50)] string InventoryNumber,
    [Required, StringLength(140)] string Name,
    [EnumDataType(typeof(AssetCategory))] AssetCategory Category,
    [EnumDataType(typeof(AssetCondition))] AssetCondition Condition);

public sealed record SoftwareInput(
    [Required, StringLength(140)] string Name,
    [Required, StringLength(50)] string Version,
    [StringLength(140)] string? Publisher);

public sealed record InstallationInput(Guid ClassroomId, Guid SoftwareId, DateOnly InstalledOn);
public sealed record InstallationDateInput(DateOnly InstalledOn);

public sealed record ClassroomRow(Guid Id, string Building, string Number, string? Name, int Capacity, int AssetCount, int InstallationCount)
{
    public string Label => $"{Building} / {Number}";
}

public sealed record AssetRow(Guid Id, Guid ClassroomId, string InventoryNumber, string Name, AssetCategory Category, AssetCondition Condition, string ClassroomLabel);
public sealed record SoftwareRow(Guid Id, string Name, string Version, string? Publisher, int InstallationCount);
public sealed record InstallationRow(Guid ClassroomId, Guid SoftwareId, DateOnly InstalledOn, string ClassroomLabel, string SoftwareName, string Version);
public sealed record ClassroomDetails(ClassroomRow Room, List<AssetRow> Assets, List<InstallationRow> Installations);

