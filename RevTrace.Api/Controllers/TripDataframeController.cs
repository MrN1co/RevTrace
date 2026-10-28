using Microsoft.AspNetCore.Mvc;
using RevTrace.Api.Services;
using RevTrace.Shared.TripDataframe;

namespace RevTrace.Api.Controllers;


[ApiController, Route("dataframes")]
public class TripDataframeController(TripDataframeService service) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTripDataframes(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest();

        var trip = await service.GetTripDataframes(id);

        if (trip == null)
            return NotFound();

        return Ok(trip);
    }

    [HttpGet("route/{id:guid}")]
    public async Task<IActionResult> GetTripRouteDataframes(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest();

        var trip = await service.GetTripRouteDataframes(id);

        if (trip == null)
            return NotFound();

        return Ok(trip);
    }

    [HttpPost]
    public async Task<IActionResult> AddDataframeBatch([FromBody] List<TripDataframeDto> dataframeDto)
    {
        if (dataframeDto == null || dataframeDto.Count == 0)
            return BadRequest();

        var newDataframes = await service.AddDataframeBatch(dataframeDto);

        if (newDataframes == null)
            return NotFound();

        return CreatedAtAction(nameof(GetTripDataframes), new { id = newDataframes[0].TripId }, newDataframes);
    }

    [HttpDelete("{tripId:guid}/{timeStamp:datetime}")]
    public async Task<ActionResult> DeleteDataframe(Guid tripId, DateTime timeStamp)
    {
        if (await service.DeleteDataframe(tripId, timeStamp))
        {
            return NoContent();
        }

        return NotFound();
    }
}
