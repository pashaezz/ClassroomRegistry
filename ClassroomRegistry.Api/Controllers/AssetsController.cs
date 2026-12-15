using ClassroomRegistry.Domain;
using ClassroomRegistry.Domain.Contracts;
using ClassroomRegistry.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace ClassroomRegistry.Api.Controllers;

[ApiController]
[Route("api/assets")]
public sealed class AssetsController(RegistryRepository repository) : ControllerBase
{
    [HttpGet]
    public Task<List<AssetRow>> List(Guid? classroomId, CancellationToken token) =>
        repository.AssetsAsync(classroomId, token);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AssetRow>> Read(Guid id, CancellationToken token)
    {
        var row = await repository.AssetAsync(id, token);
        return row is null ? NotFound() : row;
    }

    [HttpPost]
    public async Task<IActionResult> Create(AssetInput input, CancellationToken token)
    {
        var entity = new Asset(input.ClassroomId, input.InventoryNumber, input.Name, input.Category, input.Condition);
        await repository.CreateAsync(entity, token);
        return CreatedAtAction(nameof(Read), new { id = entity.Id }, new { entity.Id });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, AssetInput input, CancellationToken token) =>
        await repository.UpdateAsync<Asset>([id], x => x.Update(input.ClassroomId, input.InventoryNumber, input.Name, input.Category, input.Condition), token)
            ? NoContent() : NotFound();

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken token) =>
        await repository.DeleteAsync<Asset>([id], token) ? NoContent() : NotFound();
}
