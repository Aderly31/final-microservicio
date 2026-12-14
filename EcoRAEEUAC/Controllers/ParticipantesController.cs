using EcoRAEEUAC.Data;
using EcoRAEEUAC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEEUAC.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ParticipantesController : Controller
    {
        private readonly AppDbContext _db;
        public ParticipantesController(AppDbContext db) => _db = db;

        // GET /Participantes  (filtros opcionales: ?tipo=  ?campanaId=  ?buscar=)
        public async Task<IActionResult> Index(string? tipo, int? campanaId, string? buscar)
        {
            var q = _db.Participantes.AsNoTracking().Include(p => p.Campana).AsQueryable();
            if (!string.IsNullOrWhiteSpace(tipo)) q = q.Where(p => p.Tipo == tipo);
            if (campanaId != null) q = q.Where(p => p.CampanaId == campanaId);
            if (!string.IsNullOrWhiteSpace(buscar)) q = q.Where(p => p.Nombre.Contains(buscar) || p.Documento.Contains(buscar));

            ViewBag.Tipo = tipo; ViewBag.CampanaId = campanaId; ViewBag.Buscar = buscar;
            ViewBag.Campanas = new SelectList(await _db.Campanas.AsNoTracking().OrderByDescending(c => c.Fecha).ToListAsync(), "Id", "Nombre");
            return View(await q.OrderByDescending(p => p.FechaRegistro).ToListAsync());
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create()
        {
            await CargarCampanas();
            return View(new Participante());
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Participante modelo)
        {
            ModelState.Remove(nameof(Participante.Campana));
            if (!ModelState.IsValid) { await CargarCampanas(); return View(modelo); }
            modelo.FechaRegistro = DateTime.Now;
            _db.Participantes.Add(modelo);
            await _db.SaveChangesAsync();
            TempData["Mensaje"] = $"Participante «{modelo.Nombre}» registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int id)
        {
            var p = await _db.Participantes.FindAsync(id);
            if (p == null) return NotFound();
            await CargarCampanas();
            return View(p);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Participante modelo)
        {
            ModelState.Remove(nameof(Participante.Campana));
            if (id != modelo.Id) return NotFound();
            if (!ModelState.IsValid) { await CargarCampanas(); return View(modelo); }

            var p = await _db.Participantes.FindAsync(id);
            if (p == null) return NotFound();
            p.Nombre = modelo.Nombre; p.Tipo = modelo.Tipo; p.Documento = modelo.Documento;
            p.Email = modelo.Email; p.Telefono = modelo.Telefono; p.CampanaId = modelo.CampanaId;
            await _db.SaveChangesAsync();
            TempData["Mensaje"] = $"Participante «{p.Nombre}» actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _db.Participantes.AsNoTracking().Include(x => x.Campana).FirstOrDefaultAsync(x => x.Id == id);
            if (p == null) return NotFound();
            return View(p);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var p = await _db.Participantes.FindAsync(id);
            if (p == null) return NotFound();
            _db.Participantes.Remove(p);
            await _db.SaveChangesAsync();
            TempData["Mensaje"] = "Participante eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        private async Task CargarCampanas() =>
            ViewBag.Campanas = new SelectList(await _db.Campanas.AsNoTracking().OrderByDescending(c => c.Fecha).ToListAsync(), "Id", "Nombre");
    }
}
