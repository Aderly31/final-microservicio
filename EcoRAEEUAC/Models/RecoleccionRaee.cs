using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcoRAEEUAC.Models
{
    // Modulo 4: Recolección de Residuos de Aparatos Eléctricos y Electrónicos (RAEE).
    public class RecoleccionRaee
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El tipo de residuo es obligatorio.")]
        [Display(Name = "Tipo de residuo")]
        public string TipoResiduo { get; set; } = "Celulares y accesorios";

        [Required(ErrorMessage = "La cantidad recolectada es obligatoria.")]
        [Range(0.1, 100000, ErrorMessage = "La cantidad debe ser mayor que 0.")]
        [Display(Name = "Cantidad recolectada (Kg)")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal CantidadKg { get; set; }

        [Required(ErrorMessage = "El lugar de recolección es obligatorio.")]
        [StringLength(150)]
        [Display(Name = "Lugar de recolección")]
        public string LugarRecoleccion { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de recolección")]
        public DateTime Fecha { get; set; } = DateTime.Today;

        [StringLength(300)]
        [Display(Name = "Observaciones")]
        public string? Observaciones { get; set; }

        [Display(Name = "Campaña relacionada (opcional)")]
        public int? CampanaId { get; set; }

        [ForeignKey(nameof(CampanaId))]
        public CampanaAmbiental? Campana { get; set; }

        // Catálogo de tipos de residuo que ofrece el formulario.
        public static readonly string[] Tipos =
        {
            "Celulares y accesorios", "Computadoras y laptops", "Pilas y baterías",
            "Televisores y monitores", "Electrodomésticos menores", "Cables y periféricos", "Otros"
        };
    }
}
