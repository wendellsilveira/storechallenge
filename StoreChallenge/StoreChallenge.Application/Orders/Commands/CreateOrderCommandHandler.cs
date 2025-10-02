using MediatR;
using StoreChallenge.Domain.Entities;
using StoreChallenge.Domain.Interfaces;

namespace StoreChallenge.Application.Orders.Commands
{
    public class CreateOrderCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateOrderCommand, Order>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Order> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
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

            await _unitOfWork.OrderRepository.AddOrder(newOrder);
            await _unitOfWork.CommitAsync();
            return newOrder;
        }
    }
}