using EcoRAEEUAC.Data;
using EcoRAEEUAC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEEUAC.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class RecoleccionController : Controller
    {
        private readonly AppDbContext _db;
        public RecoleccionController(AppDbContext db) => _db = db;

        // GET /Recoleccion  (filtros opcionales: ?tipoResiduo=  ?campanaId=)
        public async Task<IActionResult> Index(string? tipoResiduo, int? campanaId)
        {
            var q = _db.Recolecciones.AsNoTracking().Include(r => r.Campana).AsQueryable();
            if (!string.IsNullOrWhiteSpace(tipoResiduo)) q = q.Where(r => r.TipoResiduo == tipoResiduo);
            if (campanaId != null) q = q.Where(r => r.CampanaId == campanaId);

            ViewBag.TipoResiduo = tipoResiduo; ViewBag.CampanaId = campanaId;
            await CargarCampanas();
            var lista = await q.OrderByDescending(r => r.Fecha).ToListAsync();
            ViewBag.TotalKg = lista.Sum(r => r.CantidadKg);
            return View(lista);
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create()
        {
            await CargarCampanas();
            return View(new RecoleccionRaee { Fecha = DateTime.Today });
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RecoleccionRaee modelo)
        {
            ModelState.Remove(nameof(RecoleccionRaee.Campana));
            if (!ModelState.IsValid) { await CargarCampanas(); return View(modelo); }
            _db.Recolecciones.Add(modelo);
            await _db.SaveChangesAsync();
            TempData["Mensaje"] = $"Recolección de {modelo.CantidadKg:0.##} Kg de «{modelo.TipoResiduo}» registrada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int id)
        {
            var r = await _db.Recolecciones.FindAsync(id);
            if (r == null) return NotFound();
            await CargarCampanas();
            return View(r);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RecoleccionRaee modelo)
        {
            ModelState.Remove(nameof(RecoleccionRaee.Campana));
            if (id != modelo.Id) return NotFound();
            if (!ModelState.IsValid) { await CargarCampanas(); return View(modelo); }

            var r = await _db.Recolecciones.FindAsync(id);
            if (r == null) return NotFound();
            r.TipoResiduo = modelo.TipoResiduo; r.CantidadKg = modelo.CantidadKg; r.LugarRecoleccion = modelo.LugarRecoleccion;
            r.Fecha = modelo.Fecha; r.Observaciones = modelo.Observaciones; r.CampanaId = modelo.CampanaId;
            await _db.SaveChangesAsync();
            TempData["Mensaje"] = "Registro de recolección actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var r = await _db.Recolecciones.AsNoTracking().Include(x => x.Campana).FirstOrDefaultAsync(x => x.Id == id);
            if (r == null) return NotFound();
            return View(r);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var r = await _db.Recolecciones.FindAsync(id);
            if (r == null) return NotFound();
            _db.Recolecciones.Remove(r);
            await _db.SaveChangesAsync();
            TempData["Mensaje"] = "Registro de recolección eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        private async Task CargarCampanas() =>
            ViewBag.Campanas = new SelectList(await _db.Campanas.AsNoTracking().OrderByDescending(c => c.Fecha).ToListAsync(), "Id", "Nombre");
    }
}
