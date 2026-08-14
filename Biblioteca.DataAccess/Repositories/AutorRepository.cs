using Biblioteca.Entities;

namespace Biblioteca.DataAccess.Repositories
{
    public class AutorRepository : Repository<Autor>, IAutorRepository
    {
        public AutorRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
