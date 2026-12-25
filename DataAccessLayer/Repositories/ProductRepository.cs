using DataAccessLayer.Context;
using DataAccessLayer.Entities;
using DataAccessLayer.RepositoryContracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DataAccessLayer.Repositories
{
    public class ProductRepository : IProductsRepository
    {
        public ApplicationDbContext DbContext { get; }
        public ProductRepository(ApplicationDbContext dbContext)
        {
            DbContext = dbContext;
        }

        public async Task<Product?> AddProduct(Product product)
        {
            /// aab eak new product Add karna h 
            DbContext.Products.Add(product); 
            await DbContext.SaveChangesAsync();
            return product;
        }

        public async Task<bool> DeleteProduct(Guid ProductId)
        {
          Product? existingProduct= await DbContext.Products.FirstOrDefaultAsync(temp => temp.ProductId == ProductId);
            if (existingProduct == null) return false;
            DbContext.Products.Remove(existingProduct);
            await DbContext.SaveChangesAsync();
            return true;
        }

        public async Task<Product?> GetProductByConditions(Expression<Func<Product, bool>> condition)
        {
            return await DbContext.Products.FirstOrDefaultAsync(condition);
        }

        public async Task<IEnumerable<Product>> GetProducts()
        {
            // abhi bus sare Product ko get karna h .. query be like select * form product 
            return await DbContext.Products.ToListAsync();
        }

        public async Task<IEnumerable<Product?>> GetProductsByConditions(Expression<Func<Product, bool>> condition)
        {
           // aab sare Product ko return karna h based on Certain Conditions 
           return await DbContext.Products.Where(condition).ToListAsync();
        }

        public async Task<Product?> UpdateProduct(Product product)
        {
           Product? exisitingProduct= await DbContext.Products.FirstOrDefaultAsync(temp =>temp.ProductId == product.ProductId);
           if(exisitingProduct== null) return null;

           exisitingProduct.ProductName = product.ProductName;
           exisitingProduct.QuantityInStock = product.QuantityInStock;
           exisitingProduct.ProductId = product.ProductId;
           exisitingProduct.UnitPrice = product.UnitPrice;

           await DbContext.SaveChangesAsync();
           return exisitingProduct;
        }
    }
}
