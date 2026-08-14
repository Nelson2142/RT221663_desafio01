using Biblioteca.BusinessLogic;
using Biblioteca.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Biblioteca.Web.Controllers
{
    public class LibrosController : Controller
    {
        private readonly ILibroService _libroService;
        private readonly IAutorService _autorService;
        private readonly ICategoriaService _categoriaService;

        public LibrosController(ILibroService libroService, IAutorService autorService, ICategoriaService categoriaService)
        {
            _libroService = libroService;
            _autorService = autorService;
            _categoriaService = categoriaService;
        }

        private async Task CargarListasAsync(int? autorId = null, int? categoriaId = null)
        {
            // Se proyecta el nombre completo para que el combo no muestre autores duplicados
            var autores = (await _autorService.GetAllAsync())
                .Select(a => new { a.AutorID, NombreCompleto = $"{a.Nombre} {a.Apellido}" })
                .ToList();

            var categorias = await _categoriaService.GetAllAsync();

            ViewData["AutorID"] = new SelectList(autores, "AutorID", "NombreCompleto", autorId);
            ViewData["CategoriaID"] = new SelectList(categorias, "CategoriaID", "Nombre", categoriaId);
        }

        // GET: Libros
        public async Task<IActionResult> Index()
        {
            return View(await _libroService.GetAllAsync());
        }

        // GET: Libros/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var libro = await _libroService.GetByIdAsync(id.Value);
            if (libro == null) return NotFound();

            return View(libro);
        }

        // GET: Libros/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasAsync();
            return View();
        }

        // POST: Libros/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LibroID,Titulo,FechaPublicacion,AutorID,CategoriaID")] Libro libro)
        {
            if (ModelState.IsValid)
            {
                await _libroService.CreateAsync(libro);
                return RedirectToAction(nameof(Index));
            }
            await CargarListasAsync(libro.AutorID, libro.CategoriaID);
            return View(libro);
        }

        // GET: Libros/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var libro = await _libroService.GetByIdAsync(id.Value);
            if (libro == null) return NotFound();

            await CargarListasAsync(libro.AutorID, libro.CategoriaID);
            return View(libro);
        }

        // POST: Libros/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LibroID,Titulo,FechaPublicacion,AutorID,CategoriaID")] Libro libro)
        {
            if (id != libro.LibroID) return NotFound();

            if (ModelState.IsValid)
            {
                if (!await _libroService.ExistsAsync(id)) return NotFound();

                await _libroService.UpdateAsync(libro);
                return RedirectToAction(nameof(Index));
            }
            await CargarListasAsync(libro.AutorID, libro.CategoriaID);
            return View(libro);
        }

        // GET: Libros/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var libro = await _libroService.GetByIdAsync(id.Value);
            if (libro == null) return NotFound();

            return View(libro);
        }

        // POST: Libros/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _libroService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
