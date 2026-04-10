using FluentValidation;
using OrderManager.Application.DTOs.Product.Request;

namespace OrderManager.Application.Validators.Product
{
    public class CreateProductRequestValidator : AbstractValidator<CreateProductRequestDTO>
    {
        public CreateProductRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("O produto deve ter um nome.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("O preço do produto deve ser maior que zero.");
        }
    }
}
