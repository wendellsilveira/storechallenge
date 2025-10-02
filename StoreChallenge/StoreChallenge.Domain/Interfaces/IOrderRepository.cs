using StoreChallenge.Domain.Entities;

namespace StoreChallenge.Domain.Interfaces
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetOrders();

        Task<Order> GetOrderById(int orderId);

        Task<Order> AddOrder(Order order);

        void UpdateOrder(Order order);

        Task DeleteOrder(int orderId);
    }
}