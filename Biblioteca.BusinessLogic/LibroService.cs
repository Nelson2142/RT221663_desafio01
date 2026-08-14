using Biblioteca.DataAccess.Repositories;
using Biblioteca.Entities;

namespace Biblioteca.BusinessLogic
{
    public class LibroService : ILibroService
    {
        private readonly ILibroRepository _libroRepository;

        public LibroService(ILibroRepository libroRepository)
        {
            _libroRepository = libroRepository;
        }

        public async Task<IEnumerable<Libro>> GetAllAsync() => await _libroRepository.GetAllWithDetailsAsync();

        public async Task<Libro?> GetByIdAsync(int id) => await _libroRepository.GetByIdWithDetailsAsync(id);

        public async Task CreateAsync(Libro libro)
        {
            await _libroRepository.AddAsync(libro);
            await _libroRepository.SaveChangesAsync();
        }

        public async Task UpdateAsync(Libro libro)
        {
            _libroRepository.Update(libro);
            await _libroRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var libro = await _libroRepository.GetByIdAsync(id);
            if (libro != null)
            {
                _libroRepository.Remove(libro);
                await _libroRepository.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id) => await _libroRepository.ExistsAsync(id);
    }
}
