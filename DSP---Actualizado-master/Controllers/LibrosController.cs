using DSP.Data;
using DSP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DSP.Controllers
{
    public class LibrosController : Controller
    {
        private readonly LibreriaDbContext _context;

        public LibrosController(LibreriaDbContext context)
        {
            _context = context;
        }

        // Listado de libros
        public async Task<IActionResult> Index()
        {
            var libros = await _context.Libros.Include(l => l.Autor).ToListAsync();
            return View(libros);
        }

        // Crear libro (GET)
        public IActionResult Create()
        {
            return View();
        }

        // Crear libro (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Libro libro)
        {
            if (ModelState.IsValid)
            {
                _context.Libros.Add(libro);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "📚 Libro registrado con éxito";
                return RedirectToAction(nameof(Index));
            }
            return View(libro);
        }

        // Editar libro (GET)
        public async Task<IActionResult> Edit(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro == null) return NotFound();
            return View(libro);
        }

        // Editar libro (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Libro libro)
        {
            if (id != libro.LibroId) return BadRequest();

            if (ModelState.IsValid)
            {
                _context.Update(libro);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "✏️ Libro editado con éxito";
                return RedirectToAction(nameof(Index));
            }
            return View(libro);
        }

        // Eliminar libro (GET)
        public async Task<IActionResult> Delete(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro == null) return NotFound();
            return View(libro);
        }

        // Eliminar libro (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro != null)
            {
                _context.Libros.Remove(libro);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "🗑️ Libro eliminado con éxito";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}