using MediatR;
using StoreChallenge.Domain.Entities;

namespace StoreChallenge.Application.Products.Commands
{
    public class DeleteProductCommand : ProductCommandBase
    {
        public int Id { get; set; }
    }
}