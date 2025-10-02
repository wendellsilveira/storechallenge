using StoreChallenge.Domain.Entities;

namespace StoreChallenge.Domain.Interfaces
{
    public interface IOrderItemRepository
    {
        Task<IEnumerable<OrderItem>> GetOrderItens();

        Task<OrderItem> GetOrderItemById(int orderItemId);

        Task<OrderItem> AddOrderItem(OrderItem orderItem);

        void UpdateOrderItem(OrderItem orderItem);

        Task DeleteOrderItem(int orderItemId);
    }
}