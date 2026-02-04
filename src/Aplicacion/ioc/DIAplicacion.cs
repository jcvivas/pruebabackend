using Aplicacion.Admin;
using Aplicacion.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;


namespace Aplicacion.IoC
{
    [ExcludeFromCodeCoverage]
    public static class DIAplicacion
    {
        public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            services.AddScoped<ICategoriaApp, CategoriaApp>();
            services.AddScoped<IProductoApp, ProductoApp>();
            services.AddScoped<IProveedorApp, ProveedorApp>();
            services.AddScoped<IProductoProveedorLoteApp, ProductoProveedorLoteApp>();

            services.AddScoped<IMonitoreoInventarioApp, MonitoreoInventarioApp>();
            services.AddScoped<IEliminacionApp, EliminacionApp>();

            services.AddScoped<IAuthApp, AuthApp>(); 

            return services;
        }
    }
}
