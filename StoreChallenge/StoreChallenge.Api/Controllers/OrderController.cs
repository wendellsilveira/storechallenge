using MediatR;
using Microsoft.AspNetCore.Mvc;
using StoreChallenge.Application.Orders.Commands;
using StoreChallenge.Application.Orders.Queries;
using StoreChallenge.Domain.Entities;

namespace StoreChallenge.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrderController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Order>))]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _mediator.Send(new GetAllOrdersQuery());
            return Ok(orders);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Order))]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _mediator.Send(new GetOrderByIdQuery(id));
            if (order is null) return NotFound();
            return Ok(order);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Order))]
        public async Task<IActionResult> CreateOrder(CreateOrderCommand command)
        {
            var created = await _mediator.Send(command);
            command.Id = created.Id;
            return Ok(command);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Order))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateOrder(int id, UpdateOrderCommand command)
        {
            command.Id = id;
            var updated = await _mediator.Send(command);
            return updated is null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Order))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var command = new DeleteOrderCommand() { Id = id };
            var deleted = await _mediator.Send(command);
            return deleted is null ? NotFound() : Ok(deleted);
        }
    }
}