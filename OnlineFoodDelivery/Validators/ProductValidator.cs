using FluentValidation;
//using System.Diagnostics.Metrics;
using OnlineFoodDelivery.Models;

namespace OnlineFoodDelivery.Validators
{
    public class ProductValidators : AbstractValidator<Product>
    {
        public ProductValidators()
        {

            RuleFor(x => x.ProductName)
                 .NotEmpty().WithMessage("Product Name is required.")
                  .Length(3, 20)
                 .MaximumLength(100).WithMessage("Product Name cannot exceed 100 characters.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.")
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than zero.");

            RuleFor(x => x.Quantity)
                .GreaterThanOrEqualTo(0).WithMessage("Quantity cannot be negative.");








        }
    }
}

