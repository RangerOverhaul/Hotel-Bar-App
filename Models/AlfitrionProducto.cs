using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApp.Models
{
    public class AlfitrionProducto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }


        // FKs
        public int AlfitrionId { get; set; }  // FK → Cliente.Id
        public int HabitacionId { get; set; } // FK → Habitacion.Id
        public int ProductoId { get; set; }   // FK → Producto.Id

        public int CompraCantidad { get; set; }
        public decimal CompraTotal { get; set; }
        public DateTime CompraFecha { get; set; } = DateTime.Now;

        // Navegación
        [ForeignKey(nameof(AlfitrionId))]
        public Cliente Cliente { get; set; } = null!;

        [ForeignKey(nameof(HabitacionId))]
        public Habitacion Habitacion { get; set; } = null!;

        [ForeignKey(nameof(ProductoId))]
        public Producto Producto { get; set; } = null!;
    }
}
