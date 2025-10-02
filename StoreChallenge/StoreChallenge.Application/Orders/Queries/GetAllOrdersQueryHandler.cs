using MediatR;
using StoreChallenge.Application.DTOs;
using StoreChallenge.Application.Mappers;
using StoreChallenge.Domain.Interfaces;

namespace StoreChallenge.Application.Orders.Queries
{
    internal class GetAllOrdersQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllOrdersQuery, IEnumerable<OrderDTO>>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<IEnumerable<OrderDTO>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
        {
            var existing = await _unitOfWork.OrderRepository.GetOrders();

            return OrderMapper.ToDtoList(existing);
        }
    }
}