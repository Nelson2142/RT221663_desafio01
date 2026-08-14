using Biblioteca.Entities;

namespace Biblioteca.BusinessLogic
{
    public interface IAutorService
    {
        Task<IEnumerable<Autor>> GetAllAsync();
        Task<Autor?> GetByIdAsync(int id);
        Task CreateAsync(Autor autor);
        Task UpdateAsync(Autor autor);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
