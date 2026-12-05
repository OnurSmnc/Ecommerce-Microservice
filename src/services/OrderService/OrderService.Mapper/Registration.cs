using Microsoft.Extensions.DependencyInjection;

namespace OrderService.Mapper
{
    public static class Registiration
    {
        public static void AddCustomMapper(this IServiceCollection services)
        {
            services.AddSingleton<Application.Interfaces.IMapper, AutoMapper.Mapper>();
        }

    }
}
