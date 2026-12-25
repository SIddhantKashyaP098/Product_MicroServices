using BusinessLogicLayer.DTO;
using DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace BusinessLogicLayer.ServiceContract
{
    public  interface IProductService
    {
        // Business logic to get All Product 
        Task<List<ProductResponse?>> GetProducts();

       Task<List<ProductResponse?>> GetProductsByConditions(Expression<Func<Product, bool>>Conditions);
       Task<ProductResponse?> GetProductByConditions(Expression<Func<Product, bool>>Conditions);

        Task<ProductResponse?> AddProduct(AddProductRequest addProductRequest);
        Task<ProductResponse?> UpdateProduct(ProductUpdateRequest productUpdateRequest);
        Task<bool> DeleteProduct(Guid ProductId);




    }
}
