using FluentValidation;
using OrderManager.Application.DTOs.Product.Request;

namespace OrderManager.Application.Validators.Product
{
    public class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequestDTO>
    {
        public UpdateProductRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("O produto deve ter um nome.")
                .When(x => x.Name is not null);

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("O preço do produto deve ser maior que zero.")
                .When(x => x.Price.HasValue);
        }
    }
}
