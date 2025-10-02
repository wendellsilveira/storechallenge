using MediatR;
using StoreChallenge.Application.DTOs;

namespace StoreChallenge.Application.Orders.Queries
{
    public class GetAllOrdersQuery : IRequest<IEnumerable<OrderDTO>> { }
}