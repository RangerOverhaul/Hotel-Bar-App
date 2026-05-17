using System;

namespace HotelApp.ViewModels
{
    public class VisitaHistorialViewModel
    {
        public string HabitacionNombre { get; set; } = string.Empty;
        public int HabitacionNumero { get; set; }
        public DateTime Entrada { get; set; }
        public DateTime? Salida { get; set; }
        public decimal? Total { get; set; }

        public string SalidaTexto => Salida.HasValue
            ? Salida.Value.ToString("HH:mm")
            : "En curso";

        public string Duracion
        {
            get
            {
                if (!Salida.HasValue) return "En curso";
                var diff = Salida.Value - Entrada;
                return diff.TotalHours >= 1
                    ? $"{(int)diff.TotalHours}h {diff.Minutes}m"
                    : $"{diff.Minutes}m";
            }
        }
    }
}