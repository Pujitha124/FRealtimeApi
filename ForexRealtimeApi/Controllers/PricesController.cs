using ForexRealtimeApi.Features.Prices.Commands;
using ForexRealtimeApi.Features.Prices.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PricesController : ControllerBase
{
    private readonly IMediator _mediator;

    public PricesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{symbol}")]
    [Authorize]
    public async Task<IActionResult> GetLatestPrice(string symbol)
    {
        var price = await _mediator.Send(new GetLatestPriceQuery { Symbol = symbol });
        if (price == null)
            return NotFound("Price not found.");

        return Ok(price);
    }

    [HttpPost("update")]
    [Authorize]
    public async Task<IActionResult> UpdatePrice([FromBody] UpdatePriceCommand command)
    {
        var updatedPrice = await _mediator.Send(command);
        if (updatedPrice == null)
            return BadRequest("Failed to update price.");

        return Ok(updatedPrice);
    }

}
