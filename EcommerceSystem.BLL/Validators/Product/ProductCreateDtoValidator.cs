using FluentValidation;

namespace EcommerceSystem.BLL
{
    public class ProductCreateDtoValidator : AbstractValidator<ProductCreateDTO>
    {
        public ProductCreateDtoValidator()
        {

            RuleFor(p => p.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MinimumLength(3).WithMessage("Title must be at least 3 characters long.")
                .MaximumLength(100).WithMessage("Title must not exceed 100 characters.");

            RuleFor(p => p.Description)
                .NotEmpty().WithMessage("Description is required.")
                .MinimumLength(10).WithMessage("Description must be at least 10 characters long.")
                .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");

            RuleFor(p => p.Price)
                .GreaterThan(0).WithMessage("Price must be greater than zero.");

            RuleFor(p => p.Count)
                .GreaterThanOrEqualTo(0).WithMessage("Count must be zero or greater.");

            RuleFor(p => p.CategoryId)
                .GreaterThan(0).WithMessage("A valid CategoryId is required.");
        }
    }
}
