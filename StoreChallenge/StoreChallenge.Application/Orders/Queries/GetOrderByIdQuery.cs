using MediatR;
using StoreChallenge.Application.DTOs;

namespace StoreChallenge.Application.Orders.Queries
{
    public class GetOrderByIdQuery : IRequest<OrderDTO>
    {
        public int Id { get; set; }

        public GetOrderByIdQuery(int id)
        {
            Id = id;
        }
    }
}