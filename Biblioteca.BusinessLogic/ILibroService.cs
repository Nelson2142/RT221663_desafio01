using Biblioteca.Entities;

namespace Biblioteca.BusinessLogic
{
    public interface ILibroService
    {
        Task<IEnumerable<Libro>> GetAllAsync();
        Task<Libro?> GetByIdAsync(int id);
        Task CreateAsync(Libro libro);
        Task UpdateAsync(Libro libro);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
