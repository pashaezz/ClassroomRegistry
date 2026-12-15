using ClassroomRegistry.Domain;
using ClassroomRegistry.Domain.Contracts;
using ClassroomRegistry.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace ClassroomRegistry.Api.Controllers;

[ApiController]
[Route("api/installations")]
public sealed class InstallationsController(RegistryRepository repository) : ControllerBase
{
    [HttpGet]
    public Task<List<InstallationRow>> List(Guid? classroomId, Guid? softwareId, CancellationToken token) =>
        repository.InstallationsAsync(classroomId, softwareId, token);

    [HttpGet("{classroomId:guid}/{softwareId:guid}")]
    public async Task<ActionResult<InstallationRow>> Read(Guid classroomId, Guid softwareId, CancellationToken token)
    {
        var row = await repository.InstallationAsync(classroomId, softwareId, token);
        return row is null ? NotFound() : row;
    }

    [HttpPost]
    public async Task<IActionResult> Create(InstallationInput input, CancellationToken token)
    {
        var entity = new Installation(input.ClassroomId, input.SoftwareId, input.InstalledOn);
        await repository.CreateAsync(entity, token);
        return CreatedAtAction(nameof(Read), new { entity.ClassroomId, entity.SoftwareId },
            new { entity.ClassroomId, entity.SoftwareId });
    }

    [HttpPut("{classroomId:guid}/{softwareId:guid}")]
    public async Task<IActionResult> Update(Guid classroomId, Guid softwareId, InstallationDateInput input, CancellationToken token) =>
        await repository.UpdateAsync<Installation>([classroomId, softwareId], x => x.UpdateDate(input.InstalledOn), token)
            ? NoContent() : NotFound();

    [HttpDelete("{classroomId:guid}/{softwareId:guid}")]
    public async Task<IActionResult> Delete(Guid classroomId, Guid softwareId, CancellationToken token) =>
        await repository.DeleteAsync<Installation>([classroomId, softwareId], token) ? NoContent() : NotFound();
}
