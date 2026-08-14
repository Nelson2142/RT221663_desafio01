using Biblioteca.DataAccess.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Biblioteca.BusinessLogic.Services
{
    /// <summary>
    /// Registra las dependencias de la Capa de Negocio y, a su vez, invoca el
    /// registro de la capa inferior (Acceso a Datos). Así se respeta el flujo
    /// Web -> BusinessLogic -> DataAccess -> Entities.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServiceConnector(
            this IServiceCollection services, string connectionString)
        {
            services.AddScoped<IAutorService, AutorService>();
            services.AddScoped<ICategoriaService, CategoriaService>();
            services.AddScoped<ILibroService, LibroService>();

            services.AddRepositoryConnector(connectionString);

            return services;
        }
    }
}
