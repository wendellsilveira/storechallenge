using MediatR;
using StoreChallenge.Domain.Entities;

namespace StoreChallenge.Application.Orders.Commands
{
    public class OrderCommandBase : IRequest<Order>
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public DateTime OrderDate { get; set; }

        //public decimal TotalAmount { get; set; }

        public string Status { get; set; }

        //public ICollection<OrderItem> Itens { get; set; }
        public ICollection<OrderItemCommand> Itens { get; set; }
    }

    public class OrderItemCommand
    {
        //public int OrderId { get; set; }
        //public Order Order { get; set; }
        public int ProductId { get; set; }
        //public Product Product { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        //public decimal TotalPrice { get; set; }
    }
}