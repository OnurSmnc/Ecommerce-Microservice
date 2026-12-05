using MediatR;
using OrderService.Domain.DTOs;
using Shared.Common.Models;


namespace OrderService.Application.Features.Orders.Commands.CreateOrder
{
    public class CreateOrderCommandRequest : IRequest<ApiResponse<object>> 
    {
        public string BuyerId { get; set; } = string.Empty;

        public AddressDto ShippingAddress { get; set; } = new();

    }
}
