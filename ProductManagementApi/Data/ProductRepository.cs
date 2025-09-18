using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductManagementApi.Data.Entitity;
using System.Linq.Expressions;

namespace ProductManagementApi.Data
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<List<Product>> GetProductsAsync(Expression<Func<Product, bool>> query);
        Task<Product?> GetProductByIdAsync(int id);
        Task<bool> AddProductAsync(Product product);
        Task<bool> UpdateProductAsync(Product updateProduct);
        Task<bool> DeleteProductAsync(Product product);

    }

    public class ProductRepository : IProductRepository
    {
        private readonly ProductDbContext _dbContext;
        public ProductRepository(ProductDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _dbContext.Products.ToListAsync();            
        }

        public async Task<List<Product>> GetProductsAsync(Expression<Func<Product,bool>> query)
        {
            return await _dbContext.Products.Where(query).ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _dbContext.Products.FindAsync(id);
        }

        public async Task<bool> AddProductAsync(Product product)
        {
            _dbContext.Products.Add(product);
            return await _dbContext.SaveChangesAsync() > 0 ? true : false;            
        }

        public async Task<bool> UpdateProductAsync(Product updateProduct)
        {
            // find product
            var product = _dbContext.Products.Find(updateProduct.Id);

            if (product == null)  // product not found 
            {
                return false;
            }

            product.ProductName = updateProduct.ProductName;
            product.Price = updateProduct.Price;

            return await _dbContext.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteProductAsync(Product product)
        {            
            _dbContext.Products.Remove(product);

            return await _dbContext.SaveChangesAsync() > 0;
        }
    }
}
