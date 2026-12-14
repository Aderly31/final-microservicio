using System.ComponentModel.DataAnnotations;

namespace EcoRAEEUAC.Models
{
    // Datos que completa el propio usuario al inscribirse como participante en una campaña.
    public class InscripcionViewModel
    {
        public int CampanaId { get; set; }
        public string CampanaNombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El tipo de participante es obligatorio.")]
        [Display(Name = "Tipo de participante")]
        public string Tipo { get; set; } = "Estudiante";

        [Required(ErrorMessage = "El documento/código es obligatorio.")]
        [StringLength(20)]
        [Display(Name = "DNI / código")]
        public string Documento { get; set; } = string.Empty;

        [StringLength(9, MinimumLength = 9, ErrorMessage = "El teléfono debe tener 9 dígitos.")]
        [RegularExpression(@"^\d{9}$", ErrorMessage = "El teléfono debe tener 9 dígitos.")]
        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }
    }
}
