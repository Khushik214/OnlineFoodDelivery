using FluentValidation;
using OnlineFoodDelivery.Models;

namespace OnlineFoodDelivery.Validators
{
    public class OrderDetailsValidator : AbstractValidator<OrderDetails>
    {
        public OrderDetailsValidator()
        {
            RuleFor(x => x.Quantity).Cascade(CascadeMode.Stop)
            // cascade ae aek rule stop na karvu joye chalu rehvu joye
            //contiune ae defult mode che cascade ma
            .NotEmpty().WithMessage("Quantity is required.")
            .WithMessage("Quantity must be a valid number.");
            

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Amount must be greater than zero.");

            RuleFor(x => x.Discount)
                .InclusiveBetween(0, 100).WithMessage("Discount must be between 0% " + " and 100% inclusive.");


            RuleFor(x => x.TotalAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Total amount cannot be negative.");




        }
    }
}
