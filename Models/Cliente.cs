using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApp.Models
{
    public class Cliente
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string AlfitrionNombre { get; set; } = string.Empty;

        [Required]
        public string AlfitrionCedula { get; set; } = string.Empty;

        public string AlfitrionNumeroTelefono { get; set; } = string.Empty;

        public decimal AlfitrionCuentaAPagar { get; set; } = 0;

        public int AlfitrionAcompanantesNumero { get; set; } = 0;

        // Navegación
        public ICollection<AlfitrionProducto> Productos { get; set; } = new List<AlfitrionProducto>();
        public ICollection<AlfitrionHabitacion> Habitaciones { get; set; } = new List<AlfitrionHabitacion>();

        public ICollection<Cover> Covers { get; set; } = new List<Cover>();
    }
}
