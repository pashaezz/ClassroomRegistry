using ClassroomRegistry.Domain;
using ClassroomRegistry.Domain.Contracts;
using ClassroomRegistry.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace ClassroomRegistry.Api.Controllers;

[ApiController]
[Route("api/classrooms")]
public sealed class ClassroomsController(RegistryRepository repository) : ControllerBase
{
    [HttpGet]
    public Task<List<ClassroomRow>> List(CancellationToken token) =>
        repository.RoomsAsync(token);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ClassroomDetails>> Read(Guid id, CancellationToken token)
    {
        var row = await repository.RoomAsync(id, token);
        return row is null ? NotFound() : row;
    }

    [HttpPost]
    public async Task<IActionResult> Create(ClassroomInput input, CancellationToken token)
    {
        var entity = new Classroom(input.Building, input.Number, input.Name, input.Capacity);
        await repository.CreateAsync(entity, token);
        return CreatedAtAction(nameof(Read), new { id = entity.Id }, new { entity.Id });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, ClassroomInput input, CancellationToken token) =>
        await repository.UpdateAsync<Classroom>([id], x => x.Update(input.Building, input.Number, input.Name, input.Capacity), token)
            ? NoContent() : NotFound();

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken token) =>
        await repository.DeleteAsync<Classroom>([id], token) ? NoContent() : NotFound();
}
