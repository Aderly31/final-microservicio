using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcoRAEEUAC.Models
{
    // Modulo 3: Material educativo digital (infografías, videos, documentos PDF, noticias).
    public class MaterialEducativo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(150)]
        [Display(Name = "Título")]
        public string Titulo { get; set; } = string.Empty;

        // Infografía | Video | Documento PDF | Noticia
        [Required(ErrorMessage = "El tipo de material es obligatorio.")]
        [Display(Name = "Tipo de material")]
        public string Tipo { get; set; } = "Infografía";

        [StringLength(600)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        // Enlace externo (p. ej. un video) o ruta del archivo subido (p. ej. /uploads/material/xxx.pdf).
        [StringLength(300)]
        [Display(Name = "Enlace o archivo")]
        public string? UrlRecurso { get; set; }

        [Display(Name = "Fecha de publicación")]
        public DateTime FechaPublicacion { get; set; } = DateTime.Now;

        [Display(Name = "Campaña relacionada (opcional)")]
        public int? CampanaId { get; set; }

        [ForeignKey(nameof(CampanaId))]
        public CampanaAmbiental? Campana { get; set; }
    }
}
