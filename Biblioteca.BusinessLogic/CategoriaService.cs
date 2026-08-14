using Biblioteca.DataAccess.Repositories;
using Biblioteca.Entities;

namespace Biblioteca.BusinessLogic
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<IEnumerable<Categoria>> GetAllAsync() => await _categoriaRepository.GetAllAsync();

        public async Task<Categoria?> GetByIdAsync(int id) => await _categoriaRepository.GetByIdAsync(id);

        public async Task CreateAsync(Categoria categoria)
        {
            await _categoriaRepository.AddAsync(categoria);
            await _categoriaRepository.SaveChangesAsync();
        }

        public async Task UpdateAsync(Categoria categoria)
        {
            _categoriaRepository.Update(categoria);
            await _categoriaRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var categoria = await _categoriaRepository.GetByIdAsync(id);
            if (categoria != null)
            {
                _categoriaRepository.Remove(categoria);
                await _categoriaRepository.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id) => await _categoriaRepository.ExistsAsync(id);
    }
}
