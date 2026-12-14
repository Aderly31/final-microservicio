using System.ComponentModel.DataAnnotations;

namespace EcoRAEEUAC.Models
{
    // Modulo 1: Campañas Ambientales.
    // Una campaña agrupa participantes, material educativo y recolecciones de RAEE.
    public class CampanaAmbiental
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la campaña es obligatorio.")]
        [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
        [Display(Name = "Nombre de la campaña")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha")]
        public DateTime Fecha { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "El lugar es obligatorio.")]
        [StringLength(150)]
        [Display(Name = "Lugar")]
        public string Lugar { get; set; } = string.Empty;

        [Required(ErrorMessage = "El responsable es obligatorio.")]
        [StringLength(100)]
        [Display(Name = "Responsable")]
        public string Responsable { get; set; } = string.Empty;

        [StringLength(600, ErrorMessage = "La descripción no puede superar los 600 caracteres.")]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        // Colecciones de navegación (no se guardan en la tabla Campanas).
        public List<Participante> Participantes { get; set; } = new();
        public List<RecoleccionRaee> Recolecciones { get; set; } = new();
        public List<MaterialEducativo> Materiales { get; set; } = new();

        // Estado calculado a partir de la fecha: no se guarda en la base de datos.
        [Display(Name = "Estado")]
        public string Estado =>
            Fecha.Date > DateTime.Today ? "Planificada" :
            Fecha.Date == DateTime.Today ? "En curso" : "Finalizada";
    }
}
