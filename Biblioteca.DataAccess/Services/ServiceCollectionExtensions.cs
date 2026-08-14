using Biblioteca.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Biblioteca.DataAccess.Services
{
    /// <summary>
    /// Registra las dependencias propias de la Capa de Acceso a Datos.
    /// De esta forma la Capa de Presentación no necesita conocer los detalles
    /// internos (DbContext, repositorios) de esta capa.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddRepositoryConnector(
            this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<IAutorRepository, AutorRepository>();
            services.AddScoped<ICategoriaRepository, CategoriaRepository>();
            services.AddScoped<ILibroRepository, LibroRepository>();

            return services;
        }
    }
}
