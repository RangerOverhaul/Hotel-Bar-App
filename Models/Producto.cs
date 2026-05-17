using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace HotelApp.Models
{
    public class Producto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string ProductoNombre { get; set; } = string.Empty;

        [Required]
        public string ProductoCodigo { get; set; } = string.Empty;

        public decimal ProductoPrecio { get; set; }

        public string ProductoDescripcion { get; set; } = string.Empty;

        public int ProductoCantidadDisponible { get; set; }

        // Navegación
        public ICollection<AlfitrionProducto> AlfitrionProductos { get; set; } = new List<AlfitrionProducto>();
    }
}
