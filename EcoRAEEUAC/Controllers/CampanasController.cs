using EcoRAEEUAC.Data;
using EcoRAEEUAC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEEUAC.Controllers
{
    [Authorize]
    public class CampanasController : Controller
    {
        private readonly AppDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        public CampanasController(AppDbContext db, UserManager<ApplicationUser> userManager) { _db = db; _userManager = userManager; }

        // GET /Campanas  (búsqueda opcional por nombre o lugar) — pública: cualquiera puede ver las campañas.
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? buscar)
        {
            var q = _db.Campanas.AsNoTracking()
                .Include(c => c.Participantes)
                .Include(c => c.Recolecciones)
                .AsSplitQuery()
                .AsQueryable();
            if (!string.IsNullOrWhiteSpace(buscar))
                q = q.Where(c => c.Nombre.Contains(buscar) || c.Lugar.Contains(buscar) || c.Responsable.Contains(buscar));

            ViewBag.Buscar = buscar;
            return View(await q.OrderByDescending(c => c.Fecha).ToListAsync());
        }

        // Pública: cualquiera puede ver el detalle de una campaña.
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var c = await _db.Campanas.AsNoTracking()
                .Include(x => x.Participantes)
                .Include(x => x.Recolecciones)
                .Include(x => x.Materiales)
                .AsSplitQuery()
                .FirstOrDefaultAsync(x => x.Id == id);
            if (c == null) return NotFound();
            return View(c);
        }

        // GET /Campanas/Inscribirme/5  (un usuario logueado se registra como participante de la campaña)
        public async Task<IActionResult> Inscribirme(int id)
        {
            var c = await _db.Campanas.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (c == null) return NotFound();

            var usuario = await _userManager.GetUserAsync(User);
            if (usuario?.Email != null && await _db.Participantes.AnyAsync(p => p.CampanaId == id && p.Email == usuario.Email))
            {
                TempData["Mensaje"] = $"Ya estás inscrito en «{c.Nombre}».";
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(new InscripcionViewModel { CampanaId = id, CampanaNombre = c.Nombre });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Inscribirme(InscripcionViewModel modelo)
        {
            var c = await _db.Campanas.AsNoTracking().FirstOrDefaultAsync(x => x.Id == modelo.CampanaId);
            if (c == null) return NotFound();
            modelo.CampanaNombre = c.Nombre;

            var usuario = await _userManager.GetUserAsync(User);
            if (usuario == null) return Forbid();

            if (await _db.Participantes.AnyAsync(p => p.CampanaId == modelo.CampanaId && p.Email == usuario.Email))
            {
                TempData["Mensaje"] = $"Ya estás inscrito en «{c.Nombre}».";
                return RedirectToAction(nameof(Details), new { id = modelo.CampanaId });
            }

            if (!ModelState.IsValid) return View(modelo);

            _db.Participantes.Add(new Participante
            {
                Nombre = string.IsNullOrWhiteSpace(usuario.NombreCompleto) ? usuario.Email! : usuario.NombreCompleto,
                Tipo = modelo.Tipo,
                Documento = modelo.Documento,
                Email = usuario.Email,
                Telefono = modelo.Telefono,
                CampanaId = modelo.CampanaId,
                FechaRegistro = DateTime.Now,
            });
            await _db.SaveChangesAsync();
            TempData["Mensaje"] = $"Te inscribiste correctamente en «{c.Nombre}».";
            return RedirectToAction(nameof(Details), new { id = modelo.CampanaId });
        }

        [Authorize(Roles = "Administrador")]
        public IActionResult Create() => View(new CampanaAmbiental { Fecha = DateTime.Today });

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CampanaAmbiental modelo)
        {
            if (!ModelState.IsValid) return View(modelo);
            _db.Campanas.Add(modelo);
            await _db.SaveChangesAsync();
            TempData["Mensaje"] = $"Campaña «{modelo.Nombre}» registrada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int id)
        {
            var c = await _db.Campanas.FindAsync(id);
            if (c == null) return NotFound();
            return View(c);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CampanaAmbiental modelo)
        {
            if (id != modelo.Id) return NotFound();
            if (!ModelState.IsValid) return View(modelo);

            var c = await _db.Campanas.FindAsync(id);
            if (c == null) return NotFound();
            c.Nombre = modelo.Nombre; c.Fecha = modelo.Fecha; c.Lugar = modelo.Lugar;
            c.Responsable = modelo.Responsable; c.Descripcion = modelo.Descripcion;
            await _db.SaveChangesAsync();
            TempData["Mensaje"] = $"Campaña «{c.Nombre}» actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var c = await _db.Campanas.AsNoTracking()
                .Include(x => x.Participantes).Include(x => x.Recolecciones).Include(x => x.Materiales)
                .AsSplitQuery()
                .FirstOrDefaultAsync(x => x.Id == id);
            if (c == null) return NotFound();
            return View(c);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var c = await _db.Campanas.Include(x => x.Participantes).Include(x => x.Recolecciones).Include(x => x.Materiales)
                .AsSplitQuery()
                .FirstOrDefaultAsync(x => x.Id == id);
            if (c == null) return NotFound();

            if (c.Participantes.Any())
            {
                TempData["Error"] = "No se puede eliminar: la campaña tiene participantes registrados.";
                return RedirectToAction(nameof(Index));
            }

            // Las recolecciones y materiales quedan sin campaña (no se eliminan, solo se desvinculan).
            foreach (var r in c.Recolecciones) r.CampanaId = null;
            foreach (var m in c.Materiales) m.CampanaId = null;
            _db.Campanas.Remove(c);
            await _db.SaveChangesAsync();
            TempData["Mensaje"] = "Campaña eliminada correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
