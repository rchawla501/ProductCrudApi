using Microsoft.EntityFrameworkCore;
using ProductManagementApi.Data.Entitity;

namespace ProductManagementApi.Data
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options) 
            : base(options) {}

        public DbSet<Product> Products { get; set; }


        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<Product>().Property(p => p.Id).ValueGeneratedOnAdd();
        //    modelBuilder.Entity<Product>().au
        //    base.OnModelCreating(modelBuilder);
        //}
    }
}
