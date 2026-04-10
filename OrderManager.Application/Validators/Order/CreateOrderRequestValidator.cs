using FluentValidation;
using OrderManager.Application.DTOs.Order.Request;

namespace OrderManager.Application.Validators.Order
{
    public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequestDTO>
    {
        public CreateOrderRequestValidator()
        {
            RuleFor(x => x.BuyerId)
                .GreaterThan(0).WithMessage("O pedido deve ter um comprador.");

            RuleFor(x => x.Items)
                .NotEmpty().WithMessage("O pedido deve ter pelo menos um item.");

            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(x => x.ProductId)
                    .GreaterThan(0).WithMessage("O item deve referenciar um produto.");

                item.RuleFor(x => x.Quantity)
                    .GreaterThan(0).WithMessage("A quantidade do item deve ser maior que zero.");
            });
        }
    }
}
