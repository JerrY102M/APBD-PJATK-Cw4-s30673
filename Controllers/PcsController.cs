using Microsoft.AspNetCore.Mvc;
using Tut7.Api.DTOs;
using Tut7.Api.Services;

namespace Tut7.Api.Controllers;

[ApiController]
[Route("api/pcs")]
public class PcsController(IPcsService pcsService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ICollection<PcDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ICollection<PcDto>>> GetAll(CancellationToken cancellationToken)
    {
        var pcs = await pcsService.GetAllAsync(cancellationToken);
        return Ok(pcs);
    }

    [HttpGet("{id:int}/components")]
    [ProducesResponseType(typeof(PcComponentsResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PcComponentsResponseDto>> GetByIdWithComponents(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var pc = await pcsService.GetByIdWithComponentsAsync(id, cancellationToken);
        if (pc is null)
        {
            return NotFound($"PC with id {id} was not found.");
        }

        return Ok(pc);
    }

    [HttpPost]
    [ProducesResponseType(typeof(PcDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PcDto>> Create(
        [FromBody] PcCreateUpdateDto request,
        CancellationToken cancellationToken)
    {
        var createdPc = await pcsService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(
            nameof(GetByIdWithComponents),
            new { id = createdPc.Id },
            createdPc);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(PcDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PcDto>> Update(
        [FromRoute] int id,
        [FromBody] PcCreateUpdateDto request,
        CancellationToken cancellationToken)
    {
        var updatedPc = await pcsService.UpdateAsync(id, request, cancellationToken);
        if (updatedPc is null)
        {
            return NotFound($"PC with id {id} was not found.");
        }

        return Ok(updatedPc);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var deleted = await pcsService.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound($"PC with id {id} was not found.");
        }

        return NoContent();
    }
}
