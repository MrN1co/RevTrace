using Microsoft.AspNetCore.Mvc;
using RevTrace.Api.Services;
using RevTrace.Shared.Vehicle;

namespace RevTrace.Api.Controllers;

[ApiController, Route("vehicles")]
public class VehicleController(VehicleService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<VehicleListDto>>> GetAll()
    {
        return Ok(await service.GetAll());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VehicleDetailsDto>> GetById(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest();
        
        var vehicle = await service.GetById(id);
        
        if (vehicle == null)
            return NotFound();
        
        
        return Ok(vehicle);
    }

    [HttpPost]
    public ActionResult<VehicleDetailsDto> Create([FromBody] VehicleCreateDto vehicle)
    {
        var newVehicle = service.Create(vehicle);
        
        return CreatedAtAction(nameof(Create), new { id = newVehicle.VehicleId }, vehicle);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] VehicleCreateDto vehicle)
    {
        var updatedVehicle = await service.UpdateById(vehicle);
        if (updatedVehicle == null)
            return NotFound();
        
        return Ok(updatedVehicle);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (await service.DeleteById(id))
        {
            return NoContent();
        }
        return NotFound();
    }
}