using System.ComponentModel.DataAnnotations;

namespace Parcial1Programacion3_SgarvossaCeleste.Models
{
    public class Vehiculo
    {
        [Key]
        public string patente { get; set; }

        [Range(1950, 2026, ErrorMessage = "El año no puede ser menor a 1950, ni mayor a 2026.")]
        public int anio { get; set; }

        [Required]  
        public string nombreDuenio { get; set; }

        [Required]
        public int tipoVehiculoId { get; set; }

        public TipoVehiculo? TipoVehiculo { get; set; }
    }
}
