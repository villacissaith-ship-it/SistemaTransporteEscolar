using System.ComponentModel.DataAnnotations;

namespace SistemaTransporteEscolar.Models
{
    public class Conductor
    {
        [Key]
        public int ConductorId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La licencia es obligatoria")]
        [StringLength(30)]
        public string Licencia { get; set; } = string.Empty;

        [StringLength(20)]
        public string Telefono { get; set; } = string.Empty;

        // Un conductor puede tener asignados varios vehículos a lo largo del tiempo
        public ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();

        public override string ToString() => Nombre;
    }
}
