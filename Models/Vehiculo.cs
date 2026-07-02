using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaTransporteEscolar.Models
{
    public class Vehiculo
    {
        [Key]
        public int VehiculoId { get; set; }

        [Required(ErrorMessage = "La placa es obligatoria")]
        [StringLength(15)]
        public string Placa { get; set; } = string.Empty;

        [Required(ErrorMessage = "El modelo es obligatorio")]
        [StringLength(50)]
        public string Modelo { get; set; } = string.Empty;

        [Range(1, 100, ErrorMessage = "La capacidad debe ser mayor a 0")]
        public int Capacidad { get; set; }

        // FK: cada vehículo tiene un conductor asignado
        public int? ConductorId { get; set; }

        [ForeignKey(nameof(ConductorId))]
        public Conductor? Conductor { get; set; }

        // Un vehículo puede tener asignada una ruta
        public Ruta? Ruta { get; set; }

        public override string ToString() => $"{Placa} - {Modelo}";
    }
}
