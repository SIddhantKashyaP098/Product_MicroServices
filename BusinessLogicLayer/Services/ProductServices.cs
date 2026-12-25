using AutoMapper;
using BusinessLogicLayer.DTO;
using BusinessLogicLayer.ServiceContract;
using BusinessLogicLayer.Validators;
using DataAccessLayer.Entities;
using DataAccessLayer.RepositoryContracts;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace BusinessLogicLayer.Services
{
    public class ProductServices : IProductService
    {
        private readonly IValidator<AddProductRequest> addProductRequestvalidator;
        private readonly IValidator<ProductUpdateRequest> productUpdateRequestValidator;

        public ProductServices(IProductsRepository productsRepository, IValidator<AddProductRequest> AddProductRequestvalidator, IValidator<ProductUpdateRequest> ProductUpdateRequestValidator, IMapper mapper)
        {
            ProductsRepository = productsRepository;
            addProductRequestvalidator = AddProductRequestvalidator;
            productUpdateRequestValidator = ProductUpdateRequestValidator;
            Mapper = mapper;
        }

        public IProductsRepository ProductsRepository { get; }
        public IMapper Mapper { get; }

        public async Task<ProductResponse?> AddProduct(AddProductRequest addProductRequest)
        {
            // check if request itself is null or what 
            if(addProductRequest == null)
            {
               throw new ArgumentNullException(nameof(addProductRequest));
            }

            await addProductRequestvalidator.ValidateAndThrowAsync(addProductRequest);

            // now map AddProductRequest to Product .. so that we can use Repositories to add Product 

            Product ProductInput= Mapper.Map<Product>(addProductRequest);

            Product? AddedProduct = await ProductsRepository.AddProduct(ProductInput);
            if (AddedProduct == null) return null;

           ProductResponse NewAddedProduct= Mapper.Map<ProductResponse>(ProductInput);

            return NewAddedProduct;

        }

        public async Task<bool> DeleteProduct(Guid ProductId)
        {
          bool DeletedProduct=  await ProductsRepository.DeleteProduct(ProductId);
          return DeletedProduct;
        }

        public async Task<ProductResponse?> GetProductByConditions(Expression<Func<Product, bool>> Conditions)
        {
            Product? product=await ProductsRepository.GetProductByConditions(Conditions);
            if(product == null) return null;
            ProductResponse productResponse= Mapper.Map<ProductResponse>(product);
            return productResponse;
        }

        public async Task<List<ProductResponse>> GetProducts()
        {
            IEnumerable<Product?> products = await ProductsRepository.GetProducts();

            if (products == null)
                return new List<ProductResponse>();

            //List<ProductResponse> productResponses = new List<ProductResponse>();

            //foreach (var product in products)
            //{
            //    productResponses.Add(Mapper.Map<ProductResponse>(product));
            //}

            //return productResponses;

            // or u can use mapper only to do that 
            IEnumerable<ProductResponse> productResponses=  Mapper.Map<IEnumerable<ProductResponse>>(products);
            return productResponses.ToList();
        }

        public async Task<List<ProductResponse?>> GetProductsByConditions(Expression<Func<Product, bool>> Conditions)
        {
            IEnumerable<Product?>products= await ProductsRepository.GetProductsByConditions(Conditions);
            if (products == null) return null;
            IEnumerable<ProductResponse?>productResponses = Mapper.Map<IEnumerable<ProductResponse>>(products);
            return productResponses.ToList();
        }

        public async Task<ProductResponse?> UpdateProduct(ProductUpdateRequest productUpdateRequest)
        {
            if (productUpdateRequest == null)
                throw new ArgumentNullException(nameof(productUpdateRequest));

            await productUpdateRequestValidator.ValidateAndThrowAsync(productUpdateRequest);

            Product productToUpdate = Mapper.Map<Product>(productUpdateRequest);
            Product? updatedProduct = await ProductsRepository.UpdateProduct(productToUpdate);
            if (updatedProduct == null) return null;

            return Mapper.Map<ProductResponse>(updatedProduct);
        }
    }
}
