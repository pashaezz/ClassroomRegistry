using ClassroomRegistry.Domain;
using ClassroomRegistry.Domain.Contracts;
using ClassroomRegistry.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace ClassroomRegistry.Api.Controllers;

[ApiController]
[Route("api/software")]
public sealed class SoftwareController(RegistryRepository repository) : ControllerBase
{
    [HttpGet]
    public Task<List<SoftwareRow>> List(CancellationToken token) =>
        repository.ProgramsAsync(token);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SoftwareRow>> Read(Guid id, CancellationToken token)
    {
        var row = await repository.ProgramAsync(id, token);
        return row is null ? NotFound() : row;
    }

    [HttpPost]
    public async Task<IActionResult> Create(SoftwareInput input, CancellationToken token)
    {
        var entity = new Software(input.Name, input.Version, input.Publisher);
        await repository.CreateAsync(entity, token);
        return CreatedAtAction(nameof(Read), new { id = entity.Id }, new { entity.Id });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, SoftwareInput input, CancellationToken token) =>
        await repository.UpdateAsync<Software>([id], x => x.Update(input.Name, input.Version, input.Publisher), token)
            ? NoContent() : NotFound();

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken token) =>
        await repository.DeleteAsync<Software>([id], token) ? NoContent() : NotFound();
}
