using BusinessLogicLayer.DTO;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Validators
{
    public class UpdateProductRequestValidators : AbstractValidator<ProductUpdateRequest>
    {
        public UpdateProductRequestValidators()
        {
            RuleFor(temp => temp.ProductId).NotEmpty()
                .WithMessage("Product ID cannot be empty");

            RuleFor(temp => temp.ProductName).NotEmpty()
                .WithMessage("Product Name Cant be empty");

            RuleFor(temp => temp.CategoryOption)
                .IsInEnum().WithMessage("Category can be Electronics, HomeAppliances, Furniture, Accessories");

            RuleFor(temp => temp.UnitPrice)
                .InclusiveBetween(0, Double.MaxValue)
                .WithMessage("Unit price must be between {From} and {To}.");

            RuleFor(temp => temp.QuantityInStock)
                .InclusiveBetween(0, int.MaxValue)
                .WithMessage("Quantity in stock must be between {From} and {To}.");
        }
    }
}
