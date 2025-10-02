using StoreChallenge.Domain.Entities;

namespace StoreChallenge.Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetProducts();

        Task<Product> GetProductById(int productId);

        Task<Product> AddProduct(Product product);

        void UpdateProduct(Product product);

        Task DeleteProduct(int productId);
    }
}