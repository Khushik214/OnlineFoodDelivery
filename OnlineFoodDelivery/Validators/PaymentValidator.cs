using FluentValidation;
using OnlineFoodDelivery.Models;

namespace OnlineFoodDelivery.Validators
{
    public class PaymentValidators : AbstractValidator<Payment>
    {
        public PaymentValidators()
        {
          

            RuleFor(x => x.TotalPayment)
                .NotEmpty().WithMessage("Total payment is required.")
               .WithMessage("Enter a valid amount (numeric and positive).");

            RuleFor(x => x.PaymentStatus)
                .NotEmpty().WithMessage("Payment status is required.")
                .MaximumLength(30).WithMessage("Payment status cannot exceed 30 characters.");

        }

        private bool BeAValidAmount(string arg)
        {
            throw new NotImplementedException();
        }
    }
}
