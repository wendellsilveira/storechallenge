using MediatR;
using StoreChallenge.Domain.Entities;
using StoreChallenge.Domain.Interfaces;

namespace StoreChallenge.Application.Products.Commands
{
    public class CreateProductCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateProductCommand, Product>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Product> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var newProduct = new Product(request.Name, request.Price);
            await _unitOfWork.ProductRepository.AddProduct(newProduct);
            await _unitOfWork.CommitAsync();
            return newProduct;
        }
    }
}
