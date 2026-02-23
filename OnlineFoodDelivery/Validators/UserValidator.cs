using FluentValidation;
//using System.Diagnostics.Metrics;
using OnlineFoodDelivery.Models;

namespace OnlineFoodDelivery.Validators
{
    public class UserValidator : AbstractValidator<User>
    {
        public UserValidator()
        {
           
             RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("User name is required.")
             .Length(3, 20)
            .MaximumLength(100).WithMessage("User name must be under 100 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Enter a valid email address.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address is required.")
                .MaximumLength(200).WithMessage("Address must be under 200 characters.");

            //RuleFor(x => x.Mobile)
            //    .InclusiveBetween(1000000000, 9999999999)
            //    .WithMessage("Mobile number must be a 10-digit number.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters.")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$")
              .WithMessage("Password must be at least 6 characters and include uppercase, lowercase, number, and special character.");


            //RuleFor(x => x.Role)
            //    .NotEmpty().WithMessage("Role is required.")
            //    .Must(role => new[] { "Admin", "Byer", "Seller" }.Contains(role))
            //    .WithMessage("Role must be Admin, User, or Seller.");


        }
    }
}
