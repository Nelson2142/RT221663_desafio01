using Biblioteca.Entities;

namespace Biblioteca.DataAccess.Repositories
{
    public interface ILibroRepository : IRepository<Libro>
    {
        // Métodos propios de Libro: necesitamos traer Autor y Categoria juntos (JOIN)
        Task<IEnumerable<Libro>> GetAllWithDetailsAsync();
        Task<Libro?> GetByIdWithDetailsAsync(int id);
    }
}
