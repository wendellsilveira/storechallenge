using StoreChallenge.Domain.Validation;
using System.Text.Json.Serialization;

namespace StoreChallenge.Domain.Entities
{
    public sealed class Product : Entity
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public Product() { }

        [JsonConstructor]
        public Product(int id, string name, decimal price)
        {
            ProductValidation.When(id < 0, "Id inválido");
            Id = id;
            Validate(name, price);
        }

        public Product(string name, decimal price)
        {
            Validate(name, price);
        }

        public void Update(string name, decimal price)
        {
            Validate(name, price);
        }

        private void Validate(string name, decimal price)
        {
            ProductValidation.When(string.IsNullOrEmpty(name), "Nome inválido");
            ProductValidation.When(price == 0, "Preço inválido");
            Name = name;
            Price = price;
        }
    }
}