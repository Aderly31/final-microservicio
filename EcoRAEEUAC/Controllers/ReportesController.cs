using System.Text;
using EcoRAEEUAC.Data;
using EcoRAEEUAC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEEUAC.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ReportesController : Controller
    {
        private readonly AppDbContext _db;
        public ReportesController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var campanas = await _db.Campanas.AsNoTracking()
                .Include(c => c.Participantes).Include(c => c.Recolecciones)
                .AsSplitQuery().ToListAsync();
            var participantes = await _db.Participantes.AsNoTracking().ToListAsync();
            var materiales = await _db.Materiales.AsNoTracking().ToListAsync();
            var recolecciones = await _db.Recolecciones.AsNoTracking().Include(r => r.Campana).ToListAsync();

            var totalKg = recolecciones.Sum(r => r.CantidadKg);
            var vm = new ReporteViewModel
            {
                TotalCampanas = campanas.Count,
                CampanasPlanificadas = campanas.Count(c => c.Estado == "Planificada"),
                CampanasEnCurso = campanas.Count(c => c.Estado == "En curso"),
                CampanasFinalizadas = campanas.Count(c => c.Estado == "Finalizada"),

                TotalParticipantes = participantes.Count,
                TotalEstudiantes = participantes.Count(p => p.Tipo == "Estudiante"),
                TotalDocentes = participantes.Count(p => p.Tipo == "Docente"),
                TotalCiudadanos = participantes.Count(p => p.Tipo == "Ciudadano"),

                TotalMateriales = materiales.Count,
                TotalRaeeKg = totalKg,
                KgPorParticipante = participantes.Count > 0 ? Math.Round(totalKg / participantes.Count, 2) : 0,
                ParticipantesPorCampana = campanas.Count > 0 ? Math.Round((double)participantes.Count / campanas.Count, 1) : 0,

                ParticipantesPorCampanaDetalle = campanas.Select(c => new ParticipantesPorCampanaItem(
                    c.Nombre,
                    c.Participantes.Count(p => p.Tipo == "Estudiante"),
                    c.Participantes.Count(p => p.Tipo == "Docente"),
                    c.Participantes.Count(p => p.Tipo == "Ciudadano"),
                    c.Participantes.Count)).OrderByDescending(x => x.Total).ToList(),

                RaeePorTipo = recolecciones.GroupBy(r => r.TipoResiduo)
                    .Select(g => new RaeeePorTipoItem(g.Key, g.Sum(r => r.CantidadKg)))
                    .OrderByDescending(x => x.CantidadKg).ToList(),

                RaeePorCampana = campanas.Select(c => new RaeeePorCampanaItem(c.Nombre, c.Recolecciones.Sum(r => r.CantidadKg)))
                    .Where(x => x.CantidadKg > 0).OrderByDescending(x => x.CantidadKg).ToList(),

                MaterialesPorTipo = materiales.GroupBy(m => m.Tipo)
                    .Select(g => new MaterialPorTipoItem(g.Key, g.Count())).ToList(),
            };
            return View(vm);
        }

        // Exporta el detalle de recolección de RAEE en formato CSV, para la Comisión de RSU.
        public async Task<IActionResult> ExportarRaeeCsv()
        {
            var recolecciones = await _db.Recolecciones.AsNoTracking().Include(r => r.Campana)
                .OrderBy(r => r.Fecha).ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("Fecha;TipoResiduo;CantidadKg;LugarRecoleccion;Campana;Observaciones");
            foreach (var r in recolecciones)
            {
                sb.AppendLine(string.Join(';', new[]
                {
                    r.Fecha.ToString("yyyy-MM-dd"), r.TipoResiduo, r.CantidadKg.ToString("0.##"),
                    r.LugarRecoleccion, r.Campana?.Nombre ?? "", (r.Observaciones ?? "").Replace(";", ",")
                }));
            }
            var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            return File(bytes, "text/csv", $"reporte_raee_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }
    }
}
