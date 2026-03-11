using MediatR;
using Microsoft.AspNetCore.Mvc;
using OfferService.Application.DTOs;
using OfferService.Application.Queries;
using OfferService.Application.Request;
using SharedKernel;

namespace OfferService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class OffersController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<OfferDto>), 200)]
        public async Task<ActionResult<PagedResult<OfferDto>>> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] bool? activeOnly = null,
            [FromQuery] string? search = null,
            CancellationToken ct = default)
        {
            var result = await mediator.Send(
                new GetOffersPagedQuery(pageNumber, pageSize, activeOnly, search), ct);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(OfferDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<OfferDto>> GetById(Guid id, CancellationToken ct)
        {
            var result = await mediator.Send(new GetOfferByIdQuery(id), ct);
            return Ok(result);
        }

        [HttpPost("validate")]
        [ProducesResponseType(typeof(OfferValidationResponseDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        public async Task<ActionResult<OfferValidationResponseDto>> Validate(
            [FromBody] ValidateOfferRequest req,
            CancellationToken ct)
        {
            var result = await mediator.Send(
                new ValidateOfferQuery(req.OfferCode, req.Weight, req.Distance), ct);
            return Ok(result);
        }
    }
}
