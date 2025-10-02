using MediatR;
using StoreChallenge.Domain.Entities;

namespace StoreChallenge.Application.Products.Queries
{
    public class GetAllProductsQuery : IRequest<IEnumerable<Product>>{ }
}