using MediatR;
using StoreChallenge.Domain.Entities;

namespace StoreChallenge.Application.Customers.Commands
{
    public abstract class CustomerCommandBase : IRequest<Customer>
    {
        public string? Name { get; set; }

        public string? Email { get; set; }

        public string? Phone { get; set; }
    }
}