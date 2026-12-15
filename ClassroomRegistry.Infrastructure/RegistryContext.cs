using ClassroomRegistry.Domain;
using Microsoft.EntityFrameworkCore;

namespace ClassroomRegistry.Infrastructure;

public sealed class RegistryContext(DbContextOptions<RegistryContext> options) : DbContext(options)
{
    public DbSet<Classroom> Classrooms => Set<Classroom>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<Software> Software => Set<Software>();
    public DbSet<Installation> Installations => Set<Installation>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        const string insensitive = "ORDINAL_CI";

        var room = model.Entity<Classroom>();
        room.ToTable("Classrooms", table => table.HasCheckConstraint("CK_Classrooms_Capacity", "Capacity >= 0"));
        room.Property(x => x.Building).HasMaxLength(30).UseCollation(insensitive);
        room.Property(x => x.Number).HasMaxLength(20).UseCollation(insensitive);
        room.Property(x => x.Name).HasMaxLength(140);
        room.HasIndex(x => new { x.Building, x.Number }).IsUnique();

        var asset = model.Entity<Asset>();
        asset.ToTable("Assets", table =>
        {
            table.HasCheckConstraint("CK_Assets_Category", "Category IN (1, 2)");
            table.HasCheckConstraint("CK_Assets_Condition", "Condition IN (1, 2, 3)");
        });
        asset.Property(x => x.InventoryNumber).HasMaxLength(50).UseCollation(insensitive);
        asset.Property(x => x.Name).HasMaxLength(140);
        asset.HasIndex(x => x.InventoryNumber).IsUnique();
        asset.HasOne(x => x.Classroom).WithMany(x => x.Assets)
            .HasForeignKey(x => x.ClassroomId).OnDelete(DeleteBehavior.Restrict);
        room.Navigation(x => x.Assets).HasField("assets");

        var software = model.Entity<Software>();
        software.Property(x => x.Name).HasMaxLength(140).UseCollation(insensitive);
        software.Property(x => x.Version).HasMaxLength(50).UseCollation(insensitive);
        software.Property(x => x.Publisher).HasMaxLength(140);
        software.HasIndex(x => new { x.Name, x.Version }).IsUnique();

        var installation = model.Entity<Installation>();
        installation.HasKey(x => new { x.ClassroomId, x.SoftwareId });
        installation.HasOne(x => x.Classroom).WithMany(x => x.Installations)
            .HasForeignKey(x => x.ClassroomId).OnDelete(DeleteBehavior.Restrict);
        installation.HasOne(x => x.Software).WithMany(x => x.Installations)
            .HasForeignKey(x => x.SoftwareId).OnDelete(DeleteBehavior.Restrict);
        room.Navigation(x => x.Installations).HasField("installations");
        software.Navigation(x => x.Installations).HasField("installations");

        DemoData.Configure(model);
    }
}
