using Biblioteca.BusinessLogic;
using Biblioteca.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Controllers
{
    public class AutoresController : Controller
    {
        private readonly IAutorService _autorService;

        public AutoresController(IAutorService autorService)
        {
            _autorService = autorService;
        }

        // GET: Autores
        public async Task<IActionResult> Index()
        {
            return View(await _autorService.GetAllAsync());
        }

        // GET: Autores/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var autor = await _autorService.GetByIdAsync(id.Value);
            if (autor == null) return NotFound();

            return View(autor);
        }

        // GET: Autores/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Autores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AutorID,Nombre,Apellido")] Autor autor)
        {
            if (ModelState.IsValid)
            {
                await _autorService.CreateAsync(autor);
                return RedirectToAction(nameof(Index));
            }
            return View(autor);
        }

        // GET: Autores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var autor = await _autorService.GetByIdAsync(id.Value);
            if (autor == null) return NotFound();
            return View(autor);
        }

        // POST: Autores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AutorID,Nombre,Apellido")] Autor autor)
        {
            if (id != autor.AutorID) return NotFound();

            if (ModelState.IsValid)
            {
                if (!await _autorService.ExistsAsync(id)) return NotFound();

                await _autorService.UpdateAsync(autor);
                return RedirectToAction(nameof(Index));
            }
            return View(autor);
        }

        // GET: Autores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var autor = await _autorService.GetByIdAsync(id.Value);
            if (autor == null) return NotFound();

            return View(autor);
        }

        // POST: Autores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _autorService.DeleteAsync(id);
            }
            catch (Exception)
            {
                TempData["Error"] = "No se puede eliminar el autor porque tiene libros asociados.";
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
