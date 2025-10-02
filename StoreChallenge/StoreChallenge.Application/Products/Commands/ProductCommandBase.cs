using MediatR;
using StoreChallenge.Domain.Entities;

namespace StoreChallenge.Application.Products.Commands
{
    public abstract class ProductCommandBase : IRequest<Product>
    {
        public string? Name { get; set; }

        public decimal Price { get; set; }
    }
}