using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcoRAEEUAC.Models
{
    // Modulo 2: Participantes y beneficiarios de las campañas.
    public class Participante
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(120)]
        [Display(Name = "Nombre completo")]
        public string Nombre { get; set; } = string.Empty;

        // Estudiante | Docente | Ciudadano
        [Required(ErrorMessage = "El tipo de participante es obligatorio.")]
        [Display(Name = "Tipo de participante")]
        public string Tipo { get; set; } = "Estudiante";

        [Required(ErrorMessage = "El documento/código es obligatorio.")]
        [StringLength(20)]
        [Display(Name = "DNI / código")]
        public string Documento { get; set; } = string.Empty;

        [StringLength(100)]
        [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
        [Display(Name = "Correo electrónico")]
        public string? Email { get; set; }

        [StringLength(9, MinimumLength = 9, ErrorMessage = "El teléfono debe tener 9 dígitos.")]
        [RegularExpression(@"^\d{9}$", ErrorMessage = "El teléfono debe tener 9 dígitos.")]
        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }

        [Required(ErrorMessage = "Debe seleccionar la campaña.")]
        [Display(Name = "Campaña")]
        public int CampanaId { get; set; }

        [ForeignKey(nameof(CampanaId))]
        public CampanaAmbiental? Campana { get; set; }

        [Display(Name = "Fecha de registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
