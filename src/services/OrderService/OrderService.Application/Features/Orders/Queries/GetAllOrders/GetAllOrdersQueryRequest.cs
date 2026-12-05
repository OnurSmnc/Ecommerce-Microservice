using MediatR;
using OrderService.Domain.Entities;
using Shared.Common.Models;

namespace OrderService.Application.Features.Orders.Queries.GetAllOrders
{
    public class GetAllOrdersQueryRequest : IRequest<ApiResponse<List<Order>>>
    {
    }
}
