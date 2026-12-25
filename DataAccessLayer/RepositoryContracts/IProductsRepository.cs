using DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DataAccessLayer.RepositoryContracts
{
    public  interface IProductsRepository
    {
        // get product 
        Task<IEnumerable<Product>> GetProducts();

        // Get All Products Based on Specific Conditions 
        Task<IEnumerable<Product?>> GetProductsByConditions(Expression<Func<Product, bool>> condition); 

        // Get Single Product Based on Specified Conditions 

       Task<Product?> GetProductByConditions(Expression<Func<Product, bool>> condition);

        // Add a Products 

       Task<Product?>  AddProduct(Product product);

        // update a product 

       Task<Product?> UpdateProduct(Product product);

        // Delete a Product 

       Task<bool> DeleteProduct(Guid ProductId);



    }
}
