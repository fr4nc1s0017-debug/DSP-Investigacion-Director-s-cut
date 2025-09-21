using DSP.Data;
using DSP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace DSP.Controllers
{
    public class PedidosController : Controller
    {
        private readonly LibreriaDbContext _context;
        private readonly ILogger<PedidosController> _logger;

        public PedidosController(LibreriaDbContext context, ILogger<PedidosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Listado de pedidos
        public async Task<IActionResult> Index()
        {
            var pedidos = await _context.Pedidos
                .Include(p => p.Usuario)
                .Include(p => p.Libro)
                .ToListAsync();
            return View(pedidos);
        }

        // Crear pedido (GET)
        public async Task<IActionResult> Create(int libroId)
        {
            var libro = await _context.Libros.FindAsync(libroId);
            if (libro == null)
            {
                TempData["Mensaje"] = "⚠️ Libro no encontrado.";
                return RedirectToAction("Index", "Libros");
            }

            ViewBag.Libro = libro;
            ViewBag.Usuarios = await _context.Usuarios.ToListAsync();
            return View(new Pedido());
        }

        // Crear pedido (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Pedido pedido)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Usuarios = await _context.Usuarios.ToListAsync();
                ViewBag.Libro = await _context.Libros.FindAsync(pedido.LibroId);
                return View(pedido);
            }

            pedido.Fecha = System.DateTime.Now;
            pedido.Estado = "Pendiente";
            pedido.Total = pedido.Cantidad * pedido.PrecioUnitario;

            _context.Pedidos.Add(pedido);

            // Actualizar stock
            var libro = await _context.Libros.FindAsync(pedido.LibroId);
            if (libro != null)
            {
                libro.Cantidad -= pedido.Cantidad;
            }

            await _context.SaveChangesAsync();
            TempData["Mensaje"] = "📦 Pedido registrado con éxito";
            return RedirectToAction(nameof(Index));
        }
    }
}