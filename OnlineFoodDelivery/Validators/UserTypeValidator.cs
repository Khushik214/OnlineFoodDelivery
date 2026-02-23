using FluentValidation;
using OnlineFoodDelivery.Models;

namespace OnlineFoodDelivery.Validators
{
    public class UserTypeValidator : AbstractValidator<UserType>
    {
        public UserTypeValidator()
        {
            RuleFor(u => u.UserTypeName)
                .NotNull().WithMessage("UserType name must not be empty.")
                .Length(3, 20).WithMessage("UserType name must be between 3 and 20 characters.");
        }
    }
}
