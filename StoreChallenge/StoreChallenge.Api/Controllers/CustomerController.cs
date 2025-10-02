using MediatR;
using Microsoft.AspNetCore.Mvc;
using StoreChallenge.Application.Customers.Commands;
using StoreChallenge.Application.Customers.Queries;
using StoreChallenge.Domain.Entities;

namespace StoreChallenge.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CustomerController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Customer>))]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _mediator.Send(new GetAllCustomersQuery());
            return Ok(customers);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Customer))]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _mediator.Send(new GetCustomerByIdQuery(id));
            if (customer is null) return NotFound();
            return Ok(customer);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Customer))]
        public async Task<IActionResult> CreateCustomer(CreateCustomerCommand command)
        {
            var created = await _mediator.Send(command);
            //return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            return Ok(created);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Customer))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateCustomer(int id, UpdateCustomerCommand command)
        {
            command.Id = id;
            var updated = await _mediator.Send(command);
            return updated is null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Customer))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var command = new DeleteCustomerCommand() { Id = id };
            var deleted = await _mediator.Send(command);
            return deleted is null ? NotFound() : Ok(deleted);
        }
    }
}