using MediatR;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.Behaviors;
using OrderService.Application.Features.Orders.Commands.CreateOrder;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace OrderService.Application
{
    public static class Registration
    {
        public static void AddOrderApplication(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly();

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
            services.AddTransient<IValidator<CreateOrderCommandRequest>, CreateOrderCommandValidator>();

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(FluentValidationBehavior<,>));
        }
    }
}
