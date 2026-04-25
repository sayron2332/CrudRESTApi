using CRUDRestApi.Core.Interfaces.IServices;
using CRUDRestApi.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CRUDRestApi.Core
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddCoreServices(this IServiceCollection services)
        {
            services.AddScoped<IProductService,ProductService>();
            return services;
        }
    }
}
