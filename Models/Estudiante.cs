using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaTransporteEscolar.Models
{
    public class Estudiante
    {
        [Key]
        public int EstudianteId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El grado es obligatorio")]
        [StringLength(20)]
        public string Grado { get; set; } = string.Empty;

        [StringLength(200)]
        public string Direccion { get; set; } = string.Empty;

        // FK: cada estudiante pertenece a una ruta
        public int? RutaId { get; set; }

        [ForeignKey(nameof(RutaId))]
        public Ruta? Ruta { get; set; }

        public override string ToString() => Nombre;
    }
}
