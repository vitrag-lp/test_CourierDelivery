using MediatR;
using Microsoft.AspNetCore.Mvc;
using SharedKernel;
using VehicleService.Application.Commands;
using VehicleService.Application.DTOs;
using VehicleService.Application.Queries;
// using VehicleService.Application.Request;
using VehicleService.Domain.Enums;

namespace VehicleService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class VehiclesController(IMediator mediator) : ControllerBase
    {
        [HttpGet("available")]
        [ProducesResponseType(typeof(IEnumerable<AvailableVehicleDto>), 200)]
        public async Task<ActionResult<IEnumerable<AvailableVehicleDto>>> GetAvailable(
            CancellationToken ct)
        {
            var result = await mediator.Send(new GetAvailableVehiclesQuery(), ct);
            return Ok(result);
        }
         
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<VehicleDto>), 200)]
        public async Task<ActionResult<PagedResult<VehicleDto>>> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] VehicleStatus? status = null,
            [FromQuery] VehicleType? type = null,
            [FromQuery] string? search = null,
            CancellationToken ct = default)
        {
            var result = await mediator.Send(
                new GetVehiclesPagedQuery(pageNumber, pageSize, status, type, search), ct);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(VehicleDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<VehicleDto>> GetById(Guid id, CancellationToken ct)
        {
            var result = await mediator.Send(new GetVehicleByIdQuery(id), ct);
            return Ok(result);
        }

        [HttpGet("registration/{reg}")]
        [ProducesResponseType(typeof(VehicleDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<VehicleDto>> GetByRegistration(
            string reg, CancellationToken ct)
        {
            var result = await mediator.Send(new GetVehicleByRegistrationQuery(reg), ct);
            return Ok(result);
        }

        [HttpGet("{id:guid}/history")]
        [ProducesResponseType(typeof(IEnumerable<VehicleAvailabilityHistoryDto>), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<IEnumerable<VehicleAvailabilityHistoryDto>>> GetHistory(
            Guid id, CancellationToken ct)
        {
            var result = await mediator.Send(new GetVehicleHistoryQuery(id), ct);
            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(typeof(VehicleDto), 201)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(409)]
        public async Task<ActionResult<VehicleDto>> Create(
            [FromBody] CreateVehicleRequest req,
            CancellationToken ct)
        {
            var cmd = new CreateVehicleCommand(
                req.RegistrationNumber, req.Name, req.Type,
                req.MaxSpeed, req.MaxCarriableWeight, req.Notes);

            var result = await mediator.Send(cmd, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(VehicleDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<VehicleDto>> Update(
            Guid id,
            [FromBody] UpdateVehicleRequest req,
            CancellationToken ct)
        {
            var result = await mediator.Send(
                new UpdateVehicleCommand(id, req.Name, req.MaxSpeed, req.MaxCarriableWeight, req.Notes),
                ct);
            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            await mediator.Send(new DeleteVehicleCommand(id), ct);
            return NoContent();
        }

        [HttpPatch("{id:guid}/assign")]
        [ProducesResponseType(typeof(VehicleDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<VehicleDto>> Assign(
            Guid id,
            [FromBody] AssignVehicleRequest req,
            CancellationToken ct)
        {
            var result = await mediator.Send(
                new AssignVehicleCommand(id, req.PackageId, req.PackageWeight, req.ExpectedFreeAt),
                ct);
            return Ok(result);
        }

        [HttpPatch("{id:guid}/release")]
        [ProducesResponseType(typeof(VehicleDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<VehicleDto>> Release(
            Guid id,
            [FromBody] ReasonRequest req,
            CancellationToken ct)
        {
            var result = await mediator.Send(
                new ReleaseVehicleCommand(id, req.Reason), ct);
            return Ok(result);
        }

        [HttpPatch("{id:guid}/retire")]
        [ProducesResponseType(typeof(VehicleDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<VehicleDto>> Retire(
            Guid id,
            [FromBody] ReasonRequest req,
            CancellationToken ct)
        {
            var result = await mediator.Send(
                new RetireVehicleCommand(id, req.Reason), ct);
            return Ok(result);
        }
    }

    //// ─── Request models ───────────────────────────────────────────────────────────
    public record CreateVehicleRequest(
        string RegistrationNumber,
        string Name,
        VehicleType Type,
        decimal MaxSpeed,
        decimal MaxCarriableWeight,
        string? Notes
    );

    public record UpdateVehicleRequest(
        string Name,
        decimal MaxSpeed,
        decimal MaxCarriableWeight,
        string? Notes
    );

    public record AssignVehicleRequest(
        Guid PackageId,
        decimal PackageWeight,
        DateTime? ExpectedFreeAt
    );

    public record ReasonRequest(string Reason);
}
