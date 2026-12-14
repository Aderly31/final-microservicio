using EcoRAEEUAC.Data;
using EcoRAEEUAC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEEUAC.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalCampanas = await _db.Campanas.CountAsync();
            ViewBag.TotalParticipantes = await _db.Participantes.CountAsync();
            ViewBag.TotalMateriales = await _db.Materiales.CountAsync();
            ViewBag.TotalRaeeKg = await _db.Recolecciones.SumAsync(r => (decimal?)r.CantidadKg) ?? 0m;
            return View();
        }

        public IActionResult Error() => View();

        // Verificación técnica: confirma la conexión a MySQL (visible para evidencias/pruebas).
        [HttpGet("/salud")]
        public async Task<IActionResult> Salud()
        {
            return Json(new
            {
                sistema = "EcoRAEE UAC",
                contenedor = Environment.MachineName,
                baseDatos = _db.Database.GetDbConnection().Database,
                servidorMySql = _db.Database.GetDbConnection().DataSource,
                mysqlDisponible = await _db.Database.CanConnectAsync(),
                fecha = DateTime.Now
            });
        }
    }
}
