using DeliveryService.Application.Commands;
using DeliveryService.Application.DTOs;
using DeliveryService.Application.Queries;
using DeliveryService.Application.Request;
using DeliveryService.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SharedKernel;

namespace DeliveryService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class DeliveryController(IMediator mediator) : ControllerBase
    { 
        [HttpPost("calculate")]
        [ProducesResponseType(typeof(DeliveryCostResponseDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        public async Task<ActionResult<DeliveryCostResponseDto>> Calculate(
            [FromBody] CalculateRequest req,
            CancellationToken ct)
        {
            var result = await mediator.Send(
                new CalculateDeliveryCostCommand(
                    req.PackageId,
                    req.Weight,
                    req.Distance,
                    req.BaseDeliveryCost),
                ct);
            return Ok(result);
        }

        [HttpPost("schedule")]
        [ProducesResponseType(typeof(DeliveryScheduleResponseDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        public async Task<ActionResult<DeliveryScheduleResponseDto>> Schedule(
            [FromBody] ScheduleRequest req,
            CancellationToken ct)
        {
            var result = await mediator.Send(
                new ScheduleDeliveryCommand(req.PackageId, req.Weight, req.Distance),
                ct);
            return Ok(result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<DeliveryRecordDto>), 200)]
        public async Task<ActionResult<PagedResult<DeliveryRecordDto>>> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] DeliveryStatus? status = null,
            [FromQuery] Guid? vehicleId = null,
            CancellationToken ct = default)
        {
            var result = await mediator.Send(
                new GetDeliveriesPagedQuery(pageNumber, pageSize, status, vehicleId), ct);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(DeliveryRecordDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<DeliveryRecordDto>> GetById(Guid id, CancellationToken ct)
        {
            var result = await mediator.Send(new GetDeliveryByIdQuery(id), ct);
            return Ok(result);
        }

        [HttpGet("by-package/{packageId:guid}")]
        [ProducesResponseType(typeof(DeliveryRecordDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<DeliveryRecordDto>> GetByPackageId(
            Guid packageId, CancellationToken ct)
        {
            var result = await mediator.Send(new GetDeliveryByPackageIdQuery(packageId), ct);
            return Ok(result);
        }

        [HttpPatch("{id:guid}/dispatch")]
        [ProducesResponseType(typeof(DeliveryRecordDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<DeliveryRecordDto>> Dispatch(Guid id, CancellationToken ct)
        {
            var result = await mediator.Send(new DispatchDeliveryCommand(id), ct);
            return Ok(result);
        }

        [HttpPatch("{id:guid}/complete")]
        [ProducesResponseType(typeof(DeliveryRecordDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<DeliveryRecordDto>> Complete(Guid id, CancellationToken ct)
        {
            var result = await mediator.Send(new CompleteDeliveryCommand(id), ct);
            return Ok(result);
        }

        [HttpPatch("{id:guid}/fail")]
        [ProducesResponseType(typeof(DeliveryRecordDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<DeliveryRecordDto>> Fail(
            Guid id,
            [FromBody] FailDeliveryRequest req,
            CancellationToken ct)
        {
            var result = await mediator.Send(new FailDeliveryCommand(id, req.Reason), ct);
            return Ok(result);
        }
    }

}
