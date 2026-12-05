using OrderService.Application.Bases;
using OrderService.Application.Interfaces;
using OrderService.Application.Interfaces.Services;
using OrderService.Application.Interfaces.UnitOfWork;
using OrderService.Domain.Entities;
using MediatR;
using Shared.Common.Models;

namespace OrderService.Application.Features.Orders.Commands.CreateOrder
{
    public class CreateOrderCommandHandler : BaseHandler, IRequestHandler<CreateOrderCommandRequest, ApiResponse<object>>
    {
        private readonly IMapper _mapper;
        private readonly IBasketService _basketService;

        public CreateOrderCommandHandler(
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IBasketService basketService) : base(mapper, unitOfWork)
        {
            _mapper = mapper;
            _basketService = basketService;
        }

        public async Task<ApiResponse<object>> Handle(CreateOrderCommandRequest request, CancellationToken cancellationToken)
        {
            var basket = await _basketService.GetBasketAsync(request.BuyerId, cancellationToken);
            if (basket is null || basket.Items.Count == 0)
            {
                return ApiResponse<object>.FailureResponse(404, "Basket not found or empty.");
            }

            var order = new Order(
                Guid.NewGuid(),
                request.BuyerId,
                _mapper.Map<Address>(request.ShippingAddress),
                basket.CouponCode,
                basket.DiscountRate);

            foreach (var item in basket.Items)
            {
                order.AddOrderItem(
                    item.ProductId,
                    item.ProductName,
                    item.Price,
                    item.Quantity);
            }

            await UnitOfWork.GetWriteRepository<Order>().AddAsync(order);
            await UnitOfWork.SaveChangesAsync();

            return ApiResponse<object>.SuccessResponse(
                order,
                "Order created successfully",
                201);
        }
    }
}
