using StoreChallenge.Domain.Entities;

namespace StoreChallenge.Domain.Interfaces
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<Customer>> GetCustomers();

        Task<Customer> GetCustomerById(int customerId);

        Task<Customer> AddCustomer(Customer customer);

        void UpdateCustomer(Customer customer);

        Task DeleteCustomer(int customerId);
    }
}