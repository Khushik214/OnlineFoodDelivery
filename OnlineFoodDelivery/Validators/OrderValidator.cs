using FluentValidation;
using OnlineFoodDelivery.Models;

namespace OnlineFoodDelivery.Validators
{
    public class OrderValidator : AbstractValidator<Order>
    {
        public OrderValidator()
        {

            RuleFor(x => x.OrderNo)
               .NotEmpty().WithMessage("Order number is required.")
               .WithMessage("Order number must be between 3 and 50 characters.");

            RuleFor(x => x.OrderDate)
                .NotEmpty().WithMessage("Order date is required.")
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Order date cannot be in the future.");


            RuleFor(x => x.PaymentMode)
            .NotEmpty().WithMessage("Payment mode is required.")
            .Must(mode => new[] { "Cash", "Card", "UPI", "NetBanking" }.Contains(mode))
            .WithMessage("Invalid payment mode.");

            RuleFor(x => x.TotalAmount)
                .GreaterThan(0).WithMessage("Total amount must be greater than zero.");

            RuleFor(x => x.OrderStatus)
                .NotEmpty().WithMessage("Order status is required.")
                .MaximumLength(30).WithMessage("Order status cannot exceed 30 characters.");
        }
    }
}
