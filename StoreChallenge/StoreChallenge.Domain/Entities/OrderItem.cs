using StoreChallenge.Domain.Validation;
using System.Text.Json.Serialization;

namespace StoreChallenge.Domain.Entities
{
    public sealed class OrderItem : Entity
    {
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }

        public OrderItem() { }

        [JsonConstructor]
        public OrderItem(int id, int orderId, int productId, string productName, int quantity, decimal unitPrice, decimal totalPrice)
        {
            OrderItemValidation.When(id < 0, "Id inválido");
            Id = id;
            Validate(orderId, productId, productName, quantity, unitPrice, totalPrice);
        }

        public OrderItem(int orderId, int productId, string productName, int quantity, decimal unitPrice, decimal totalPrice)
        {
            Validate(orderId, productId, productName, quantity, unitPrice, totalPrice);
        }

        public void Update(int orderId, int productId, string productName, int quantity, decimal unitPrice, decimal totalPrice)
        {
            Validate(orderId, productId, productName, quantity, unitPrice, totalPrice);
        }

        private void Validate(int orderId, int productId, string productName, int quantity, decimal unitPrice, decimal totalPrice)
        {
            OrderItemValidation.When(orderId < 0, "Id do pedido inválido");
            OrderItemValidation.When(productId < 0, "Id do produto inválido");
            OrderItemValidation.When(string.IsNullOrEmpty(productName), "Nome do produto inválido");
            OrderItemValidation.When(quantity < 0, "Quantidade do produto inválido");
            OrderItemValidation.When(unitPrice < 0, "Preço do produto inválido");
            OrderItemValidation.When(totalPrice < 0, "Total parcial inválido");
            OrderId = orderId;
            ProductId = productId;
            ProductName = productName;
            Quantity = quantity;
            UnitPrice = unitPrice;
            TotalPrice = totalPrice;
        }
    }
}