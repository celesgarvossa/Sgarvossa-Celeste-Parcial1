using System.ComponentModel.DataAnnotations;

namespace Parcial1Programacion3_SgarvossaCeleste.Models
{
    public class TipoVehiculo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Descripcion { get; set; }

        public ICollection<Vehiculo> Vehiculos { get; set; }
    }
}
