using MediatR;
using StoreChallenge.Domain.Entities;

namespace StoreChallenge.Application.Customers.Queries
{
    public class GetAllCustomersQuery : IRequest<IEnumerable<Customer>>{ }
}