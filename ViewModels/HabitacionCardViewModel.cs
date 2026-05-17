namespace HotelApp.ViewModels
{
    public class HabitacionCardViewModel
    {
        public int Id { get; set; }
        public int HabitacionNumero { get; set; }
        public string HabitacionNombre { get; set; } = string.Empty;
        public bool HabitacionDisponible { get; set; }
        public decimal HabitacionPrecioHora { get; set; }
        public string AlfitrionNombre { get; set; } = string.Empty;
        public bool HabitacionActiva { get; set; } = true;
    }
}