using ClassroomRegistry.Domain;
using Microsoft.EntityFrameworkCore;

namespace ClassroomRegistry.Infrastructure;

internal static class DemoData
{
    internal static void Configure(ModelBuilder model)
    {
        var practice = Guid.Parse("a0000000-0000-0000-0000-000000000101");
        var seminar = Guid.Parse("a0000000-0000-0000-0000-000000000204");
        var lecture = Guid.Parse("a0000000-0000-0000-0000-000000000310");
        var workshop = Guid.Parse("a0000000-0000-0000-0000-000000000312");
        var visualStudio = Guid.Parse("b0000000-0000-0000-0000-000000000001");
        var office = Guid.Parse("b0000000-0000-0000-0000-000000000002");
        var compas = Guid.Parse("b0000000-0000-0000-0000-000000000003");

        model.Entity<Classroom>().HasData(
            new { Id = practice, Building = "А", Number = "101", Name = "Лаборатория программирования", Capacity = 24 },
            new { Id = seminar, Building = "А", Number = "204", Name = "Семинарская аудитория", Capacity = 18 },
            new { Id = lecture, Building = "Б", Number = "310", Name = "Лекционная аудитория", Capacity = 48 },
            new { Id = workshop, Building = "Б", Number = "312", Name = "Лаборатория проектирования", Capacity = 16 });

        model.Entity<Software>().HasData(
            new { Id = visualStudio, Name = "Visual Studio Community", Version = "2022", Publisher = "Microsoft" },
            new { Id = office, Name = "LibreOffice", Version = "25.2", Publisher = "The Document Foundation" },
            new { Id = compas, Name = "КОМПАС-3D", Version = "v23", Publisher = "АСКОН" });

        AssetSeed(1, practice, "ПК-0101", "Рабочая станция преподавателя", AssetCategory.Equipment, AssetCondition.Serviceable);
        AssetSeed(2, practice, "ПР-0101", "Мультимедийный проектор", AssetCategory.Equipment, AssetCondition.NeedsRepair);
        AssetSeed(3, practice, "СТ-0101", "Стол преподавателя", AssetCategory.Furniture, AssetCondition.Serviceable);
        AssetSeed(4, seminar, "ДК-0204", "Маркерная доска", AssetCategory.Equipment, AssetCondition.Serviceable);
        AssetSeed(5, lecture, "ПР-0310", "Лекционный проектор", AssetCategory.Equipment, AssetCondition.Serviceable);

        Install(practice, visualStudio, 2);
        Install(practice, office, 2);
        Install(workshop, compas, 3);
        Install(workshop, office, 3);

        void AssetSeed(int id, Guid classroom, string number, string name, AssetCategory category, AssetCondition condition) =>
            model.Entity<Asset>().HasData(new
            {
                Id = Guid.Parse($"c0000000-0000-0000-0000-{id:D12}"),
                ClassroomId = classroom,
                InventoryNumber = number,
                Name = name,
                Category = category,
                Condition = condition
            });

        void Install(Guid classroom, Guid software, int day) =>
            model.Entity<Installation>().HasData(new
            {
                ClassroomId = classroom,
                SoftwareId = software,
                InstalledOn = new DateOnly(2026, 9, day)
            });
    }
}
