using CRUDRestApi.Core.Interfaces;
using CRUDRestApi.Infrastructure.AppContext;
using CRUDRestApi.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CRUDRestApi.Infrastructure
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddAppDbContext(this IServiceCollection services, string connstring)
        {
            services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseSqlServer(connstring);
                opt.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            });
            return services;
        }
        public static IServiceCollection AddGenericRepository(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            return services;
        }
    }
}
