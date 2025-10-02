using StoreChallenge.Domain.Interfaces;
using StoreChallenge.Infrastructure.Context;

namespace StoreChallenge.Infrastructure.Repositories
{
    public class UnitOfWork(AppDbContext context) : IUnitOfWork
    {
        private readonly AppDbContext _context = context;

        private ICustomerRepository _customerRepository;
        public ICustomerRepository CustomerRepository
        {
            get { return _customerRepository = _customerRepository ?? new CustomerRepository(_context); }
        }

        private IOrderRepository _orderRepository;
        public IOrderRepository OrderRepository
        {
            get { return _orderRepository = _orderRepository ?? new OrderRepository(_context); }
        }

        private IProductRepository _productRepository;
        public IProductRepository ProductRepository
        {
            get { return _productRepository = _productRepository ?? new ProductRepository(_context); }
        }

        private IOrderItemRepository _orderItemRepository;
        public IOrderItemRepository OrderItemRepository
        {
            get { return _orderItemRepository = _orderItemRepository ?? new OrderItemRepository(_context); }
        }

        public async Task CommitAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}