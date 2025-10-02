using StoreChallenge.Domain.Validation;
using System.Text.Json.Serialization;

namespace StoreChallenge.Domain.Entities
{
    public sealed class Customer : Entity
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        // Navegação
        public ICollection<Order> Orders { get; set; } = new List<Order>();

        public Customer() { }

        [JsonConstructor]
        public Customer(int id, string name, string email, string phone)
        {
            CustomerValidation.When(id < 0, "Id inválido");
            Id = id;
            Validate(name, email, phone);
        }

        public Customer(string name, string email, string phone)
        {
            Validate(name, email, phone);
        }


        public void Update(string name, string email, string phone)
        {
            Validate(name, email, phone);
        }

        private void Validate(string name, string email, string phone)
        {
            CustomerValidation.When(string.IsNullOrEmpty(name), "Nome inválido");
            CustomerValidation.When(string.IsNullOrEmpty(email), "Email inválido");
            CustomerValidation.When(string.IsNullOrEmpty(phone), "Telefone inválido");
            Name = name;
            Email = email;
            Phone = phone;
        }
    }
}