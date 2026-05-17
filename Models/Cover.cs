using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApp.Models
{
    public class Cover
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // FKs
        public int AlfitrionId { get; set; }
        public int HabitacionId { get; set; }

        [Required]
        public decimal CoverValor { get; set; }

        public string CoverDescripcion { get; set; } = string.Empty; // ej: "Botella de vino externa"

        public DateTime CoverFecha { get; set; } = DateTime.Now;

        // Navegación
        [ForeignKey(nameof(AlfitrionId))]
        public Cliente Cliente { get; set; } = null!;

        [ForeignKey(nameof(HabitacionId))]
        public Habitacion Habitacion { get; set; } = null!;
    }
}