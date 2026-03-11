using MediatR;
using Microsoft.AspNetCore.Mvc;
using PackageService.Application.Commands;
using PackageService.Application.DTOs;
using PackageService.Application.Queries;
using PackageService.Application.Request;
using PackageService.Domain.Enums;
using SharedKernel;

namespace PackageService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class PackagesController : ControllerBase
    {
        public readonly IMediator mediator;
        public PackagesController(IMediator _mediator)
        {
            mediator = _mediator;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<PackageDto>), 200)]
        public async Task<ActionResult<PagedResult<PackageDto>>> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] PackageStatus? status = null,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
        {
            var result = await mediator.Send(
                new GetPackagesPagedQuery(pageNumber, pageSize, status, search), ct);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(PackageDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<PackageDto>> GetById(Guid id, CancellationToken ct)
        {
            var result = await mediator.Send(new GetPackageByIdQuery(id), ct);
            return Ok(result);
        }

        [HttpGet("track/{trackingNumber}")]
        [ProducesResponseType(typeof(PackageDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<PackageDto>> Track(string trackingNumber, CancellationToken ct)
        {
            var result = await mediator.Send(new GetPackageByTrackingNumberQuery(trackingNumber), ct);
            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(typeof(PackageDto), 201)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        public async Task<ActionResult<PackageDto>> Create(
            [FromBody] CreatePackageRequest req,
            CancellationToken ct)
        {
            var cmd = new CreatePackageCommand()
            {
                Name = req.Name,
                Description = req.Description,
                Weight = req.Weight,
                Distance = req.Distance,
                Length = req.Length,
                Width = req.Width,
                Height = req.Height,
                SenderName = req.SenderName,
                SenderAddress = req.SenderAddress,
                RecipientName = req.RecipientName,
                RecipientAddress = req.RecipientAddress,
                BaseDeliveryCost = req.BaseDeliveryCost,
                OfferCode = req.OfferCode,
                Notes = req.Notes
            };

            var result = await mediator.Send(cmd, ct);
            return Ok(result);

            //return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(PackageDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<PackageDto>> Update(
            Guid id,
            [FromBody] UpdatePackageRequest req,
            CancellationToken ct)
        {
            var cmd = new UpdatePackageCommand(
                id, req.Name, req.Description,
                req.Weight, req.Distance,
                req.Length, req.Width, req.Height,
                req.BaseDeliveryCost, req.OfferCode, req.Notes);

            var result = await mediator.Send(cmd, ct);
            return Ok(result);
        }

        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(PackageDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<PackageDto>> UpdateStatus(
            Guid id,
            [FromBody] UpdatePackageStatusRequest req,
            CancellationToken ct)
        {
            var result = await mediator.Send(
                new UpdatePackageStatusCommand(id, req.NewStatus, req.Reason), ct);
            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            await mediator.Send(new DeletePackageCommand(id), ct);
            return NoContent();
        }
    }

}
