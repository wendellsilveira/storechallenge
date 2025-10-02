namespace StoreChallenge.Domain.Interfaces
{
    public interface IUnitOfWork
    {
        ICustomerRepository CustomerRepository { get; }

        IProductRepository ProductRepository { get; }

        IOrderRepository OrderRepository { get; }

        IOrderItemRepository OrderItemRepository { get; }

        Task CommitAsync();

        void Dispose();
    }
}