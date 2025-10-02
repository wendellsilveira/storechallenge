using Microsoft.EntityFrameworkCore;
using StoreChallenge.Domain.Entities;
using StoreChallenge.Domain.Interfaces;
using StoreChallenge.Infrastructure.Context;

namespace StoreChallenge.Infrastructure.Repositories
{
    public class OrderRepository(AppDbContext context) : IOrderRepository
    {
        protected readonly AppDbContext _context = context;

        public async Task<Order> AddOrder(Order order)
        {
            if (order is null) throw new ArgumentException(nameof(order));
            await _context.AddAsync(order);
            //await _context.SaveChangesAsync(); => Vai salvar no UnitOfWork
            return order;
        }

        public async Task DeleteOrder(int orderId)
        {
            var existing = await _context.Orders.FindAsync(orderId) ?? throw new Exception("Não encontrado");
            _context.Orders.Remove(existing);
        }

        public async Task<Order> GetOrderById(int orderId)
        {
            var existing = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Itens)
                    .ThenInclude(i => i.Product).FirstOrDefaultAsync(w => w.Id == orderId);

            if (existing is null) throw new Exception("Não encontrado");

            return existing;
        }

        public async Task<IEnumerable<Order>> GetOrders()
        {
            var existing = await _context.Orders
                .Include(c => c.Customer)
                .Include(i => i.Itens)
                    .ThenInclude(p => p.Product).ToListAsync();

            return existing ?? Enumerable.Empty<Order>();
        }

        public void UpdateOrder(Order order)
        {
            if (order is null) throw new ArgumentException(nameof(order));
            _context.Orders.Update(order);
        }
    }
}