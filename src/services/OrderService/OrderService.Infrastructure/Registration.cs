using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.Interfaces.Repositories;
using OrderService.Application.Interfaces.Services;
using OrderService.Application.Interfaces.UnitOfWork;
using OrderService.Infrastructure.Context;
using OrderService.Infrastructure.Repositories;
using OrderService.Infrastructure.Services;
using OrderUnitOfWork = OrderService.Infrastructure.UnitOfWork.UnitOfWork;

namespace OrderService.Infrastructure
{
    public static class Registration
    {
        public static IServiceCollection AddOrderInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "ConnectionStrings:DefaultConnection is not configured.");

            services.AddDbContext<OrderDbContext>(options =>
                options.UseNpgsql(connectionString, npgsqlOptions =>
                    npgsqlOptions.EnableRetryOnFailure()));

            services.AddScoped(typeof(IReadRepository<>), typeof(ReadRepository<>));
            services.AddScoped(typeof(IWriteRepository<>), typeof(WriteRepository<>));

            services.AddScoped<IUnitOfWork, OrderUnitOfWork>();

            var basketServiceUrl = configuration["BasketService:BaseUrl"]
                ?? throw new InvalidOperationException("BasketService:BaseUrl is not configured.");
            services.AddHttpClient<IBasketService, BasketServiceClient>(client =>
            {
                client.BaseAddress = new Uri(basketServiceUrl.TrimEnd('/') + "/");
            });

            return services;
        }
    }
}
