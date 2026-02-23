using FluentValidation;
using OnlineFoodDelivery.Models; // Adjust if your model is in a different namespace

namespace OnlineFoodDelivery.Validators
{
    public class PaymentModeValidators : AbstractValidator<PaymentMode>
    {
        public PaymentModeValidators()
        {
            RuleFor(x => x.PaymentModeName)
                .NotEmpty().WithMessage("Payment Mode Name is required.")
                .Length(3, 50).WithMessage("Payment Mode Name must be between 3 and 50 characters.");
        }
    }
}
