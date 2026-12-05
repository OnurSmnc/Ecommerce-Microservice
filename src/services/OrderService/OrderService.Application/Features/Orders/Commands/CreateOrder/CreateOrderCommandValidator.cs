using FluentValidation;

namespace OrderService.Application.Features.Orders.Commands.CreateOrder
{
    public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommandRequest>
    {
        public CreateOrderCommandValidator()
        {
            RuleFor(x => x.BuyerId).NotEmpty().MaximumLength(100);
            RuleFor(x => x.ShippingAddress)
                .NotNull()
                .DependentRules(() =>
                {
                    RuleFor(x => x.ShippingAddress.Line1).NotEmpty().MaximumLength(200);
                    RuleFor(x => x.ShippingAddress.City).NotEmpty().MaximumLength(100);
                    RuleFor(x => x.ShippingAddress.State).NotEmpty().MaximumLength(100);
                    RuleFor(x => x.ShippingAddress.PostalCode).NotEmpty().MaximumLength(20);
                    RuleFor(x => x.ShippingAddress.Country).NotEmpty().MaximumLength(100);
                });

        }
    }
}
