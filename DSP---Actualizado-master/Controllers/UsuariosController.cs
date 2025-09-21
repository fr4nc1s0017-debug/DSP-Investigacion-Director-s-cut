using DSP.Data;
using DSP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DSP.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly LibreriaDbContext _context;

        public UsuariosController(LibreriaDbContext context)
        {
            _context = context;
        }

        // Listado de usuarios
        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios.ToListAsync();
            return View(usuarios);
        }

        // Crear usuario (GET)
        public IActionResult Create()
        {
            return View();
        }

        // Crear usuario (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "👤 Usuario registrado con éxito";
                return RedirectToAction(nameof(Index));
            }
            return View(usuario);
        }

        // Editar usuario (GET)
        public async Task<IActionResult> Edit(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();
            return View(usuario);
        }

        // Editar usuario (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Usuario usuario)
        {
            if (id != usuario.UsuarioId) return BadRequest();

            if (ModelState.IsValid)
            {
                _context.Update(usuario);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "✏️ Usuario editado con éxito";
                return RedirectToAction(nameof(Index));
            }
            return View(usuario);
        }

        // Eliminar usuario (GET)
        public async Task<IActionResult> Delete(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();
            return View(usuario);
        }

        // Eliminar usuario (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "🗑️ Usuario eliminado con éxito";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}