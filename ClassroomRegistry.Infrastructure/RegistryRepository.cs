using System.Linq.Expressions;
using ClassroomRegistry.Domain;
using ClassroomRegistry.Domain.Contracts;
using Microsoft.EntityFrameworkCore;

namespace ClassroomRegistry.Infrastructure;

public sealed class RegistryRepository(RegistryContext db)
{
    private static readonly Expression<Func<Classroom, ClassroomRow>> RoomView = x =>
        new(x.Id, x.Building, x.Number, x.Name, x.Capacity, x.Assets.Count, x.Installations.Count);

    private static readonly Expression<Func<Asset, AssetRow>> AssetView = x =>
        new(x.Id, x.ClassroomId, x.InventoryNumber, x.Name, x.Category, x.Condition,
            x.Classroom.Building + " / " + x.Classroom.Number);

    private static readonly Expression<Func<Software, SoftwareRow>> SoftwareView = x =>
        new(x.Id, x.Name, x.Version, x.Publisher, x.Installations.Count);

    private static readonly Expression<Func<Installation, InstallationRow>> InstallationView = x =>
        new(x.ClassroomId, x.SoftwareId, x.InstalledOn,
            x.Classroom.Building + " / " + x.Classroom.Number, x.Software.Name, x.Software.Version);

    public Task<List<ClassroomRow>> RoomsAsync(CancellationToken token) =>
        db.Classrooms.AsNoTracking().OrderBy(x => x.Building).ThenBy(x => x.Number)
            .Select(RoomView).ToListAsync(token);

    public async Task<ClassroomDetails?> RoomAsync(Guid id, CancellationToken token)
    {
        var room = await db.Classrooms.AsNoTracking().Where(x => x.Id == id).Select(RoomView).SingleOrDefaultAsync(token);
        if (room is null) return null;

        var assets = await AssetsAsync(id, token);
        var installs = await InstallationsAsync(id, null, token);
        return new ClassroomDetails(room with { AssetCount = assets.Count, InstallationCount = installs.Count }, assets, installs);
    }

    public Task<List<AssetRow>> AssetsAsync(Guid? classroom, CancellationToken token) =>
        db.Assets.AsNoTracking().Where(x => classroom == null || x.ClassroomId == classroom)
            .OrderBy(x => x.InventoryNumber).Select(AssetView).ToListAsync(token);

    public Task<AssetRow?> AssetAsync(Guid id, CancellationToken token) =>
        db.Assets.AsNoTracking().Where(x => x.Id == id).Select(AssetView).SingleOrDefaultAsync(token);

    public Task<List<SoftwareRow>> ProgramsAsync(CancellationToken token) =>
        db.Software.AsNoTracking().OrderBy(x => x.Name).ThenBy(x => x.Version)
            .Select(SoftwareView).ToListAsync(token);

    public Task<SoftwareRow?> ProgramAsync(Guid id, CancellationToken token) =>
        db.Software.AsNoTracking().Where(x => x.Id == id).Select(SoftwareView).SingleOrDefaultAsync(token);

    public Task<List<InstallationRow>> InstallationsAsync(Guid? classroom, Guid? software, CancellationToken token) =>
        db.Installations.AsNoTracking().Where(x => (classroom == null || x.ClassroomId == classroom)
                                                && (software == null || x.SoftwareId == software))
            .OrderBy(x => x.Classroom.Building).ThenBy(x => x.Classroom.Number).ThenBy(x => x.Software.Name)
            .Select(InstallationView).ToListAsync(token);

    public Task<InstallationRow?> InstallationAsync(Guid classroom, Guid software, CancellationToken token) =>
        db.Installations.AsNoTracking().Where(x => x.ClassroomId == classroom && x.SoftwareId == software)
            .Select(InstallationView).SingleOrDefaultAsync(token);

    public async Task CreateAsync<T>(T entity, CancellationToken token) where T : class
    {
        db.Add(entity);
        await db.SaveChangesAsync(token);
    }

    public async Task<bool> UpdateAsync<T>(object[] key, Action<T> change, CancellationToken token) where T : class
    {
        var entity = await db.Set<T>().FindAsync(key, token);
        if (entity is null) return false;

        change(entity);
        await db.SaveChangesAsync(token);
        return true;
    }

    public async Task<bool> DeleteAsync<T>(object[] key, CancellationToken token) where T : class
    {
        var entity = await db.Set<T>().FindAsync(key, token);
        if (entity is null) return false;

        db.Remove(entity);
        await db.SaveChangesAsync(token);
        return true;
    }
}
