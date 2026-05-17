using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApp.Models
{
    public class Habitacion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int HabitacionNumero { get; set; } // ✅ Nuevo campo

        [Required]
        public string HabitacionNombre { get; set; } = string.Empty;

        public bool HabitacionActiva { get; set; } = true;

        public bool HabitacionDisponible { get; set; } = true;

        public decimal HabitacionPrecioHora { get; set; }

        // Navegación
        public ICollection<AlfitrionHabitacion> AlfitrionHabitaciones { get; set; } = new List<AlfitrionHabitacion>();
        public ICollection<Cover> Covers { get; set; } = new List<Cover>();
    }
}
