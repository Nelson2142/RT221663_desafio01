using Biblioteca.Entities;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.DataAccess.Repositories
{
    public class LibroRepository : Repository<Libro>, ILibroRepository
    {
        public LibroRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Libro>> GetAllWithDetailsAsync()
        {
            return await _dbSet
                .Include(l => l.Autor)
                .Include(l => l.Categoria)
                .ToListAsync();
        }

        public async Task<Libro?> GetByIdWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(l => l.Autor)
                .Include(l => l.Categoria)
                .FirstOrDefaultAsync(l => l.LibroID == id);
        }
    }
}
