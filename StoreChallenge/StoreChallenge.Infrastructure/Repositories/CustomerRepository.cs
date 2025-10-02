using Microsoft.EntityFrameworkCore;
using StoreChallenge.Domain.Entities;
using StoreChallenge.Domain.Interfaces;
using StoreChallenge.Infrastructure.Context;

namespace StoreChallenge.Infrastructure.Repositories
{
    public class CustomerRepository(AppDbContext context) : ICustomerRepository
    {
        protected readonly AppDbContext _context = context;

        public async Task<Customer> AddCustomer(Customer customer)
        {
            if (customer is null) throw new ArgumentException(nameof(customer));
            await _context.AddAsync(customer);
            //await _context.SaveChangesAsync(); => Vai salvar no UnitOfWork
            return customer;
        }

        public async Task DeleteCustomer(int customerId)
        {
            var existing = await _context.Customers.FindAsync(customerId) ?? throw new Exception("Não encontrado");
            _context.Customers.Remove(existing);
        }

        public async Task<Customer> GetCustomerById(int customerId)
        {
            var existing = await _context.Customers.FindAsync(customerId) ?? throw new Exception("Não encontrado");
            return existing;
        }

        public async Task<IEnumerable<Customer>> GetCustomers()
        {
            var existing = await _context.Customers.ToListAsync();
            return existing ?? Enumerable.Empty<Customer>();
        }

        public void UpdateCustomer(Customer customer)
        {
            if (customer is null) throw new ArgumentException(nameof(customer));
            _context.Customers.Update(customer);
        }
    }
}