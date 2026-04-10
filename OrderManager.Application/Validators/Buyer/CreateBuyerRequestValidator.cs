using FluentValidation;
using OrderManager.Application.DTOs.Buyer.Request;

namespace OrderManager.Application.Validators.Buyer
{
    public class CreateBuyerRequestValidator : AbstractValidator<CreateBuyerRequestDTO>
    {
        public CreateBuyerRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("O comprador deve ter um nome.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("O comprador deve ter um e-mail.")
                .EmailAddress().WithMessage("O e-mail informado é inválido.");
        }
    }
}
