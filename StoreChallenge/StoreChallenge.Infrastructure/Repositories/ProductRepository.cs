using Microsoft.EntityFrameworkCore;
using StoreChallenge.Domain.Entities;
using StoreChallenge.Domain.Interfaces;
using StoreChallenge.Infrastructure.Context;

namespace StoreChallenge.Infrastructure.Repositories
{
    public class ProductRepository(AppDbContext context) : IProductRepository
    {
        protected readonly AppDbContext _context = context;

        public async Task<Product> AddProduct(Product product)
        {
            if (product is null) throw new ArgumentException(nameof(product));
            await _context.AddAsync(product);
            //await _context.SaveChangesAsync(); => Vai salvar no UnitOfWork
            return product;
        }

        public async Task DeleteProduct(int productId)
        {
            var existing = await _context.Products.FindAsync(productId) ?? throw new Exception("Não encontrado");
            _context.Products.Remove(existing);
        }

        public async Task<Product> GetProductById(int productId)
        {
            var existing = await _context.Products.FindAsync(productId) ?? throw new Exception("Não encontrado");
            return existing;
        }

        public async Task<IEnumerable<Product>> GetProducts()
        {
            var existing = await _context.Products.ToListAsync();
            return existing ?? Enumerable.Empty<Product>();
        }

        public void UpdateProduct(Product product)
        {
            if (product is null) throw new ArgumentException(nameof(product));
            _context.Products.Update(product);
        }
    }
}