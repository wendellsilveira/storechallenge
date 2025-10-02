using MediatR;
using StoreChallenge.Domain.Entities;
using StoreChallenge.Domain.Interfaces;

namespace StoreChallenge.Application.Orders.Commands
{
    public class UpdateOrderCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateOrderCommand, Order>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Order> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
        {
            var existing = await _unitOfWork.OrderRepository.GetOrderById(request.Id) ?? throw new InvalidOperationException("Não encontrado");

            var newOrder = new Order
            {
                CustomerId = request.CustomerId,
                OrderDate = request.OrderDate,
                Status = Enum.Parse<OrderStatus>(request.Status),
                TotalAmount = request.Itens.Sum(i => i.UnitPrice * i.Quantity),
                Itens = request.Itens.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    TotalPrice = i.UnitPrice * i.Quantity
                }).ToList()
            };

            existing.Update(request.CustomerId, request.OrderDate, newOrder.TotalAmount, Enum.Parse<OrderStatus>(request.Status), newOrder.Itens);

            _unitOfWork.OrderRepository.UpdateOrder(existing);

            await _unitOfWork.CommitAsync();

            return existing;
        }
    }
}
