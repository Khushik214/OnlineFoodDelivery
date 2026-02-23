using FluentValidation;
using OnlineFoodDelivery.Models;

namespace OnlineFoodDelivery.Validators
{
    public class CategoryValidator : AbstractValidator<Category>
    {
        public CategoryValidator()
        {
            RuleFor(x => x.CategoryName)
               .NotEmpty().WithMessage("Category Name is required.")
               .Length(3, 100).WithMessage("Category Name must be between 3 and 100 characters.");
            RuleFor(category => category.UserId)
               .NotEmpty().WithMessage("User ID is required.");

        }
    }
}
