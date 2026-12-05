using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderService.Application.Bases;
using OrderService.Application.Interfaces;
using OrderService.Application.Interfaces.UnitOfWork;
using OrderService.Domain.Entities;
using Shared.Common.Models;

namespace OrderService.Application.Features.Orders.Queries.GetAllOrders
{
    public class GetAllOrdersQueryHandler : BaseHandler, IRequestHandler<GetAllOrdersQueryRequest, ApiResponse<List<Order>>>
    {
        public GetAllOrdersQueryHandler(IMapper mapper, IUnitOfWork unitOfWork)
            : base(mapper, unitOfWork)
        {
        }

        public async Task<ApiResponse<List<Order>>> Handle(
            GetAllOrdersQueryRequest request,
            CancellationToken cancellationToken)
        {
            var orders = await UnitOfWork
                .GetReadRepository<Order>()
                .GetAllAsync(
                    include: query => query.Include(order => order.OrderItems),
                    orderBy: query => query.OrderByDescending(order => order.OrderDate));

            return ApiResponse<List<Order>>.SuccessResponse(orders.ToList());
        }
    }
}
