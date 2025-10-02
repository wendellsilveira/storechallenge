using Microsoft.EntityFrameworkCore;
using StoreChallenge.Domain.Entities;
using StoreChallenge.Domain.Interfaces;
using StoreChallenge.Infrastructure.Context;

namespace StoreChallenge.Infrastructure.Repositories
{
    public class OrderItemRepository(AppDbContext context) : IOrderItemRepository
    {
        protected readonly AppDbContext _context = context;

        public async Task<OrderItem> AddOrderItem(OrderItem orderItem)
        {
            if (orderItem is null) throw new ArgumentException(nameof(orderItem));
            await _context.AddAsync(orderItem);
            //await _context.SaveChangesAsync(); => Vai salvar no UnitOfWork
            return orderItem;
        }

        public async Task DeleteOrderItem(int orderItemId)
        {
            var existing = await _context.OrderItens.FindAsync(orderItemId) ?? throw new Exception("Não encontrado");
            _context.OrderItens.Remove(existing);
        }

        public async Task<OrderItem> GetOrderItemById(int orderItemId)
        {
            var existing = await _context.OrderItens.FindAsync(orderItemId) ?? throw new Exception("Não encontrado");
            return existing;
        }

        public async Task<IEnumerable<OrderItem>> GetOrderItens()
        {
            var existing = await _context.OrderItens.ToListAsync();
            return existing ?? Enumerable.Empty<OrderItem>();
        }

        public void UpdateOrderItem(OrderItem orderItem)
        {
            if (orderItem is null) throw new ArgumentException(nameof(orderItem));
            _context.OrderItens.Update(orderItem);
        }
    }
}