using EcoRAEEUAC.Data;
using EcoRAEEUAC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEEUAC.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class MaterialEducativoController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        private static readonly string[] ExtensionesPermitidas = { ".pdf", ".png", ".jpg", ".jpeg" };
        private const long TamanoMaximoBytes = 10 * 1024 * 1024; // 10 MB

        public MaterialEducativoController(AppDbContext db, IWebHostEnvironment env) { _db = db; _env = env; }

        // GET /MaterialEducativo  (filtro opcional ?tipo=)
        public async Task<IActionResult> Index(string? tipo)
        {
            var q = _db.Materiales.AsNoTracking().Include(m => m.Campana).AsQueryable();
            if (!string.IsNullOrWhiteSpace(tipo)) q = q.Where(m => m.Tipo == tipo);
            ViewBag.Tipo = tipo;
            return View(await q.OrderByDescending(m => m.FechaPublicacion).ToListAsync());
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create()
        {
            await CargarCampanas();
            return View(new MaterialEducativo());
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MaterialEducativo modelo, IFormFile? archivo)
        {
            ModelState.Remove(nameof(MaterialEducativo.Campana));
            ModelState.Remove(nameof(MaterialEducativo.UrlRecurso));

            string? error = await ValidarArchivo(archivo);
            if (error != null) ModelState.AddModelError(string.Empty, error);
            if (archivo == null && string.IsNullOrWhiteSpace(modelo.UrlRecurso))
                ModelState.AddModelError(string.Empty, "Debe adjuntar un archivo o indicar un enlace al recurso.");

            if (!ModelState.IsValid) { await CargarCampanas(); return View(modelo); }

            if (archivo != null) modelo.UrlRecurso = await GuardarArchivo(archivo);
            modelo.FechaPublicacion = DateTime.Now;
            _db.Materiales.Add(modelo);
            await _db.SaveChangesAsync();
            TempData["Mensaje"] = $"Material «{modelo.Titulo}» publicado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int id)
        {
            var m = await _db.Materiales.FindAsync(id);
            if (m == null) return NotFound();
            await CargarCampanas();
            return View(m);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MaterialEducativo modelo, IFormFile? archivo)
        {
            ModelState.Remove(nameof(MaterialEducativo.Campana));
            ModelState.Remove(nameof(MaterialEducativo.UrlRecurso));
            if (id != modelo.Id) return NotFound();

            string? error = await ValidarArchivo(archivo);
            if (error != null) ModelState.AddModelError(string.Empty, error);

            var m = await _db.Materiales.FindAsync(id);
            if (m == null) return NotFound();
            if (archivo == null && string.IsNullOrWhiteSpace(modelo.UrlRecurso) && string.IsNullOrWhiteSpace(m.UrlRecurso))
                ModelState.AddModelError(string.Empty, "Debe adjuntar un archivo o indicar un enlace al recurso.");

            if (!ModelState.IsValid) { await CargarCampanas(); return View(modelo); }

            m.Titulo = modelo.Titulo; m.Tipo = modelo.Tipo; m.Descripcion = modelo.Descripcion; m.CampanaId = modelo.CampanaId;
            if (archivo != null)
            {
                BorrarArchivoLocal(m.UrlRecurso);   // se reemplaza: el archivo anterior ya no se usa
                m.UrlRecurso = await GuardarArchivo(archivo);
            }
            else if (!string.IsNullOrWhiteSpace(modelo.UrlRecurso)) m.UrlRecurso = modelo.UrlRecurso;
            await _db.SaveChangesAsync();
            TempData["Mensaje"] = $"Material «{m.Titulo}» actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var m = await _db.Materiales.AsNoTracking().Include(x => x.Campana).FirstOrDefaultAsync(x => x.Id == id);
            if (m == null) return NotFound();
            return View(m);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var m = await _db.Materiales.FindAsync(id);
            if (m == null) return NotFound();
            BorrarArchivoLocal(m.UrlRecurso);
            _db.Materiales.Remove(m);
            await _db.SaveChangesAsync();
            TempData["Mensaje"] = "Material educativo eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // Borra del disco un archivo subido localmente (nunca un enlace externo) al reemplazarlo o eliminar el material.
        private void BorrarArchivoLocal(string? urlRecurso)
        {
            if (string.IsNullOrWhiteSpace(urlRecurso) || !urlRecurso.StartsWith("/uploads/material/")) return;
            var ruta = Path.Combine(_env.WebRootPath, urlRecurso.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(ruta)) System.IO.File.Delete(ruta);
        }

        private async Task<string?> ValidarArchivo(IFormFile? archivo)
        {
            if (archivo == null) return null;
            if (archivo.Length <= 0) return "El archivo está vacío.";
            if (archivo.Length > TamanoMaximoBytes) return "El archivo no puede superar los 10 MB.";
            var ext = Path.GetExtension(archivo.FileName).ToLowerInvariant();
            if (!ExtensionesPermitidas.Contains(ext)) return "Solo se permiten archivos PDF, PNG o JPG.";
            await Task.CompletedTask;
            return null;
        }

        private async Task<string> GuardarArchivo(IFormFile archivo)
        {
            var carpeta = Path.Combine(_env.WebRootPath, "uploads", "material");
            Directory.CreateDirectory(carpeta);
            var nombre = $"{Guid.NewGuid():N}{Path.GetExtension(archivo.FileName).ToLowerInvariant()}";
            var ruta = Path.Combine(carpeta, nombre);
            using var stream = new FileStream(ruta, FileMode.Create);
            await archivo.CopyToAsync(stream);
            return $"/uploads/material/{nombre}";
        }

        private async Task CargarCampanas() =>
            ViewBag.Campanas = new SelectList(await _db.Campanas.AsNoTracking().OrderByDescending(c => c.Fecha).ToListAsync(), "Id", "Nombre");
    }
}
