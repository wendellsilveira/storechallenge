using MediatR;
using StoreChallenge.Domain.Entities;
using StoreChallenge.Domain.Interfaces;

namespace StoreChallenge.Application.Products.Commands
{
    public class UpdateProductCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateProductCommand, Product>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Product> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var existing = await _unitOfWork.ProductRepository.GetProductById(request.Id) ?? throw new InvalidOperationException("Não encontrado");

            existing.Update(request.Name, request.Price);

            _unitOfWork.ProductRepository.UpdateProduct(existing);

            await _unitOfWork.CommitAsync();

            return existing;
        }
    }
}
