using StoreChallenge.Domain.Validation;
using System.Text.Json.Serialization;

namespace StoreChallenge.Domain.Entities
{
    public sealed class Order : Entity
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }

        public ICollection<OrderItem> Itens { get; set; } = new List<OrderItem>();

        public Order() { }

        [JsonConstructor]
        public Order(int id, int customerId, DateTime orderDate, decimal totalAmount, OrderStatus status, ICollection<OrderItem> itens)
        {
            OrderValidation.When(id < 0, "Id inválido");
            Id = id;
            Validate(customerId, orderDate, totalAmount, status, itens);
        }

        public Order(int customerId, DateTime orderDate, decimal totalAmount, OrderStatus status, ICollection<OrderItem> itens)
        {
            Validate(customerId, orderDate, totalAmount, status, itens);
        }

        public void Update(int customerId, DateTime orderDate, decimal totalAmount, OrderStatus status, ICollection<OrderItem> itens)
        {
            Validate(customerId, orderDate, totalAmount, status, itens);
        }

        private void Validate(int customerId, DateTime orderDate, decimal totalAmount, OrderStatus status, ICollection<OrderItem> itens)
        {
            OrderValidation.When(customerId < 0, "Id do cliente inválido");
            OrderValidation.When(orderDate == DateTime.MinValue, "Email inválido");
            OrderValidation.When(totalAmount < 0, "Valor total inválido");
            //OrderValidation.When(!itens.Any(), "Pedido vazio");
            CustomerId = customerId;
            OrderDate = orderDate;
            TotalAmount = totalAmount;
            Status = status;
            Itens = itens;
        }
    }

    public enum OrderStatus
    {
        Pending,
        Processing,
        Shipped,
        Delivered,
        Cancelled
    }
}