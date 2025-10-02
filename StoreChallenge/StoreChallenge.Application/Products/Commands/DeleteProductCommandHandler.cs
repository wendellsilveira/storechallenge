using MediatR;
using StoreChallenge.Domain.Entities;
using StoreChallenge.Domain.Interfaces;

namespace StoreChallenge.Application.Products.Commands
{
    public class DeleteProductCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteProductCommand, Product>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Product> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var existing = await _unitOfWork.ProductRepository.GetProductById(request.Id) ?? throw new InvalidOperationException("Não encontrado");

            await _unitOfWork.ProductRepository.DeleteProduct(request.Id);

            await _unitOfWork.CommitAsync();

            return existing;
        }
    }
}
