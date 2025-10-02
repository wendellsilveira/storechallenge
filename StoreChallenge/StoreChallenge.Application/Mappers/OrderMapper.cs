using StoreChallenge.Application.DTOs;
using StoreChallenge.Domain.Entities;

namespace StoreChallenge.Application.Mappers
{
    public static class OrderMapper
    {
        public static OrderDTO ToDto(Order order)
        {
            if (order is null) return null;

            return new OrderDTO
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                CustomerName = order.Customer.Name,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status.ToString(),
                Itens = order.Itens.Select(item => new OrderItemDTO
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.TotalPrice
                }).ToList()
            };
        }

        public static List<OrderDTO> ToDtoList(IEnumerable<Order> orders)
        {
            return orders?.Select(ToDto).ToList();
        }
    }
}