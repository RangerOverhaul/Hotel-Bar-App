using System;

namespace HotelApp.ViewModels
{
    public class HistorialDiaViewModel
    {
        public int AsignacionId { get; set; }
        public int HabitacionId { get; set; }
        public int HabitacionNumero { get; set; }
        public string HabitacionNombre { get; set; } = string.Empty;
        public int AlfitrionId { get; set; }
        public string AlfitrionNombre { get; set; } = string.Empty;
        public DateTime HoraEntrada { get; set; }
        public DateTime? HoraSalida { get; set; }
        public decimal? Total { get; set; }
        public bool EnCurso => !HoraSalida.HasValue;
        public string TotalTexto => Total.HasValue ? $"${Total.Value:F0}" : "—";

        public string HoraEntradaTexto =>
        $"Entradax: {HoraEntrada:dd/MM/yyyy HH:mm}";

        public string Notas { get; set; } = string.Empty;

        public decimal Descuento { get; set; } = 0;
    }
}