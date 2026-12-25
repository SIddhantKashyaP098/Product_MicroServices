using BusinessLogicLayer.DTO;
using BusinessLogicLayer.Mapper;
using BusinessLogicLayer.ServiceContract;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
        {

            // Add Business Logic LayerServices in to IOc Container
            // Adding Auto mapper as Services.. like regisitering them in ioc container 

            services.AddAutoMapper(config => config.AddMaps(typeof(AddProductRequestToProductMapping).Assembly));
            services.AddScoped<IProductService, ProductServices>();
            services.AddScoped<IValidator<AddProductRequest>, AddProductRequestValidators>();
            services.AddScoped<IValidator<ProductUpdateRequest>, UpdateProductRequestValidators>();
            return services;
        }
    }
}
