using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaTransporteEscolar.Models
{
    public class Ruta
    {
        [Key]
        public int RutaId { get; set; }

        [Required(ErrorMessage = "El nombre de la ruta es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string Descripcion { get; set; } = string.Empty;

        // FK: cada ruta es cubierta por un vehículo
        public int? VehiculoId { get; set; }

        [ForeignKey(nameof(VehiculoId))]
        public Vehiculo? Vehiculo { get; set; }

        // Una ruta tiene muchos estudiantes
        public ICollection<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();

        public override string ToString() => Nombre;
    }
}
