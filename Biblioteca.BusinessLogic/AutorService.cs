using Biblioteca.DataAccess.Repositories;
using Biblioteca.Entities;

namespace Biblioteca.BusinessLogic
{
    public class AutorService : IAutorService
    {
        private readonly IAutorRepository _autorRepository;

        public AutorService(IAutorRepository autorRepository)
        {
            _autorRepository = autorRepository;
        }

        public async Task<IEnumerable<Autor>> GetAllAsync() => await _autorRepository.GetAllAsync();

        public async Task<Autor?> GetByIdAsync(int id) => await _autorRepository.GetByIdAsync(id);

        public async Task CreateAsync(Autor autor)
        {
            await _autorRepository.AddAsync(autor);
            await _autorRepository.SaveChangesAsync();
        }

        public async Task UpdateAsync(Autor autor)
        {
            _autorRepository.Update(autor);
            await _autorRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var autor = await _autorRepository.GetByIdAsync(id);
            if (autor != null)
            {
                _autorRepository.Remove(autor);
                await _autorRepository.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id) => await _autorRepository.ExistsAsync(id);
    }
}
