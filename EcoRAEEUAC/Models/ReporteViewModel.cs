namespace EcoRAEEUAC.Models
{
    // Modulo 5: Reportes e indicadores de impacto (no es una tabla, se calcula al vuelo).
    public class ReporteViewModel
    {
        public int TotalCampanas { get; set; }
        public int CampanasPlanificadas { get; set; }
        public int CampanasEnCurso { get; set; }
        public int CampanasFinalizadas { get; set; }

        public int TotalParticipantes { get; set; }
        public int TotalEstudiantes { get; set; }
        public int TotalDocentes { get; set; }
        public int TotalCiudadanos { get; set; }

        public int TotalMateriales { get; set; }
        public decimal TotalRaeeKg { get; set; }

        // Indicador de impacto social: kg de RAEE recolectados por cada participante.
        public decimal KgPorParticipante { get; set; }
        // Indicador: promedio de participantes por campaña.
        public double ParticipantesPorCampana { get; set; }

        public List<ParticipantesPorCampanaItem> ParticipantesPorCampanaDetalle { get; set; } = new();
        public List<RaeeePorTipoItem> RaeePorTipo { get; set; } = new();
        public List<RaeeePorCampanaItem> RaeePorCampana { get; set; } = new();
        public List<MaterialPorTipoItem> MaterialesPorTipo { get; set; } = new();
    }

    public record ParticipantesPorCampanaItem(string Campana, int Estudiantes, int Docentes, int Ciudadanos, int Total);
    public record RaeeePorTipoItem(string Tipo, decimal CantidadKg);
    public record RaeeePorCampanaItem(string Campana, decimal CantidadKg);
    public record MaterialPorTipoItem(string Tipo, int Cantidad);
}
