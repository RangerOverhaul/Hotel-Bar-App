using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApp.Models
{
    public class AlfitrionHabitacion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // FKs
        public int AlfitrionId { get; set; }  // FK → Cliente.Id
        public int HabitacionId { get; set; } // FK → Habitacion.Id

        public DateTime AlfitrionHabitacionHoraEntrada { get; set; }
        public DateTime? AlfitrionHabitacionHoraSalida { get; set; } // nullable, se llena al salir

        public decimal? HabitacionCuentaTotal { get; set; } // nullable, se llena al salir

        // Navegación
        [ForeignKey(nameof(AlfitrionId))]
        public Cliente Cliente { get; set; } = null!;
        public decimal Descuento { get; set; } = 0; // valor fijo a descontar del total
        public string Notas { get; set; } = string.Empty;
        [ForeignKey(nameof(HabitacionId))]
        public Habitacion Habitacion { get; set; } = null!;
    }
}
