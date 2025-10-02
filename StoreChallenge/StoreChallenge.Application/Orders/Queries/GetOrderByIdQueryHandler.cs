using MediatR;
using StoreChallenge.Application.DTOs;
using StoreChallenge.Application.Mappers;
using StoreChallenge.Domain.Interfaces;

namespace StoreChallenge.Application.Orders.Queries
{
    public class GetOrderByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetOrderByIdQuery, OrderDTO>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<OrderDTO> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var existing = await _unitOfWork.OrderRepository.GetOrderById(request.Id);

            return OrderMapper.ToDto(existing);
        }
    }
}