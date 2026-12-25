using BusinessLogicLayer.DTO;
using BusinessLogicLayer.ServiceContract;
using FluentValidation;
using FluentValidation.Results;

namespace ProductMicroservice.API.ApiEndpoints
{
    public static class ProductApiEndpoint 
    {
        public static IEndpointRouteBuilder MapApiEndPoint(this IEndpointRouteBuilder app)
        {
            // this is in Extension Method to IEndPointRouteBuiler 
            // first api is get : / api/products
            app.MapGet("/api/products", async (IProductService productService) =>
            {
            List<ProductResponse?> productResponses=   await  productService.GetProducts();
                return Results.Ok(productResponses);
            });

            // second is get Product by id : api/products/search/productid/{productID}
            app.MapGet("api/products/search/productid/{productID}", async (IProductService productService, Guid productID) =>
            {
                ProductResponse? productResponse = await productService.GetProductByConditions(temp => temp.ProductId == productID);
                return Results.Ok(productResponse);
            });

            // third one is get all products by search string : api/products/search/{searchstring}

            app.MapGet("api/products/search/{searchstring}", async (IProductService productService, string searchstring) =>
            {
            List<ProductResponse?> productByProductName= await productService.GetProductsByConditions(temp => temp.ProductName.Contains(searchstring,StringComparison.OrdinalIgnoreCase)); 

            List<ProductResponse?> productByCategoryName = await productService.GetProductsByConditions(temp => temp.Category.Contains(searchstring,StringComparison.OrdinalIgnoreCase)); 

                var Products = productByCategoryName.Union(productByProductName).ToList();
                return Results.Ok(Products); 

            });

            // 4th one : Post: api/products 

            app.MapPost("/api/products", async (IProductService productService, AddProductRequest addProductRequest, IValidator<AddProductRequest> validator) =>
            {
                // so first thing is validating the addProductRequest using fleunt Validation .. we already validated .. thats okiee 
                // but each layer should be independent of each otehr .. so controller itslef need to be self reliant 
               ValidationResult validationResult= await validator.ValidateAsync(addProductRequest);
                if (!validationResult.IsValid)
                {
                // then kya karna h ki 
                Dictionary<string, string[]> errors = validationResult.Errors.GroupBy(temp => temp.PropertyName).ToDictionary(grp => grp.Key, grp => grp.Select(a => a.ErrorMessage).ToArray());
                    return Results.ValidationProblem(errors);
                }
               ProductResponse? productResponse=  await productService.AddProduct(addProductRequest); 
                if(productResponse != null)
                {
                    return Results.Created($"/api/products/search/productid/{productResponse.ProductId}",productResponse);
                }
                return Results.Problem("Error While Adding Product");
               
            });

            // 5th one : Update Product put : api/products 

            app.MapPut("api/products", async (IProductService productService, ProductUpdateRequest updateRequest, IValidator<ProductUpdateRequest> validator) =>
            {
              ValidationResult validationResult= await validator.ValidateAsync(updateRequest);
                if (!validationResult.IsValid)
                {
                    Dictionary<string, string[]> errors = validationResult.Errors.GroupBy(temp => temp.PropertyName).ToDictionary(grp => grp.Key, grp => grp.Select(a=>a.ErrorMessage).ToArray());
                    return Results.ValidationProblem(errors);
                }
                ProductResponse? productResponse = await productService.UpdateProduct(updateRequest);
                if (productResponse != null)
                {
                    return Results.Ok(productResponse);
                }
                return Results.Problem("Error in Updating Products"); 
            });

            // 6th one : Delete Product : Delete: api/products/{productId} 

            app.MapDelete("api/products/{productId}", async (IProductService productService, Guid productID) =>
            {
              bool status =   await productService.DeleteProduct(productID);
                return Results.Ok(status);
            }); 

            return app;
        }
    }
}
