using Microsoft.EntityFrameworkCore;

namespace Biblioteca.DataAccess.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();

        public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

        public void Update(T entity) => _dbSet.Update(entity);

        public void Remove(T entity) => _dbSet.Remove(entity);

        public async Task<bool> ExistsAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);

            // IMPORTANTE: FindAsync deja la entidad "rastreada" (tracked) por el contexto.
            // Si luego se llama a Update() con otra instancia que tenga el mismo Id,
            // EF Core lanza: "The instance of entity type '...' cannot be tracked because
            // another instance with the same key value is already being tracked".
            // Por eso la desacoplamos del contexto antes de devolver el resultado.
            if (entity != null)
            {
                _context.Entry(entity).State = EntityState.Detached;
                return true;
            }

            return false;
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
