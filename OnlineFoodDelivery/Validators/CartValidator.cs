//using FluentValidation;
//using OnlineFoodDelivery.Models;

//namespace OnlineFoodDelivery.Validators
//{
//    public class CartValidators : AbstractValidator<Cart>
//    {
//        public CartValidators()
//        {
           

//            RuleFor(x => x.Quantity)
//                .NotEmpty().WithMessage("Quantity is required.")
//                .Must(BeAValidInteger).WithMessage("Quantity must be a valid number.")
//                .Must(q => int.TryParse(q, out int val) && val > 0).WithMessage("Quantity must be greater than 0.");

           
//              RuleFor(x => x.Price)
//                .NotEmpty().WithMessage("Price is required.")
//                .Must(BeAValidDecimal).WithMessage("Price must be a valid decimal number.")
//                .Must(p => decimal.TryParse(p, out decimal val) && val >= 0).WithMessage("Price must be non-negative.");

//            RuleFor(x => x.TotalAmount)
//                .NotEmpty().WithMessage("Total Amount is required.")
//                .Must(BeAValidDecimal).WithMessage("Total Amount must be a valid decimal number.")
//                .Must(t => decimal.TryParse(t, out decimal val) && val >= 0).WithMessage("Total Amount must be non-negative.");
//        }

//        private bool BeAValidInteger(string arg)
//        {
//            throw new NotImplementedException();
//        }

        

//        private bool BeAValidDecimal(string value)
//        {
//            return decimal.TryParse(value, out _);
//        }
//    }
//}
