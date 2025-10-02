using MediatR;
using StoreChallenge.Domain.Entities;
using StoreChallenge.Domain.Interfaces;

namespace StoreChallenge.Application.Orders.Commands
{
    public class DeleteOrderCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteOrderCommand, Order>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Order> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
        {
            var existing = await _unitOfWork.OrderRepository.GetOrderById(request.Id) ?? throw new InvalidOperationException("Não encontrado");

            await _unitOfWork.OrderRepository.DeleteOrder(request.Id);

            await _unitOfWork.CommitAsync();

            return existing;
        }
    }
}
