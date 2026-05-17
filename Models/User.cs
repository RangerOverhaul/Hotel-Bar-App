using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApp.Models
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public string Contrasena { get; set; } = string.Empty; // se guardará como hash BCrypt

        [Required]
        public string Cedula { get; set; } = string.Empty;

        public string Telefono { get; set; } = string.Empty;

        public bool IsAdmin { get; set; } = false;

        public DateTime? LastLogin { get; set; }
    }
}
// 111111 - pruebatest