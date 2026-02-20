using Microsoft.AspNetCore.Mvc;
using RevTrace.Api.Services;
using RevTrace.Shared.Trip;

namespace RevTrace.Api.Controllers;

[ApiController, Route("trips")]
public class TripController(TripService service) :ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPage(int page, int pageSize)
    {
        return Ok(await service.GetTripListAsync(page, pageSize));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTrip(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest();
        
        var trip = await service.GetTripAsync(id);
        
        if (trip == null)
            return NotFound();
        
        return Ok(trip);
    }

    [HttpPost]
    public IActionResult CreateTrip([FromBody] TripCreateDto trip)
    {
        var newTrip = service.CreateTrip(trip);
        
        return CreatedAtAction(nameof(CreateTrip), new { id = newTrip.TripId }, null);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateTrip([FromBody] TripListDto trip)
    {
        var updatedTrip = await service.UpdateTrip(trip);
        
        if(updatedTrip == null)
            return NotFound();
        
        return Ok(updatedTrip);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteTrip(Guid id)
    {
        if (await service.DeleteTrip(id))
        {
            return NoContent();
        }
        return NotFound();
    }
}