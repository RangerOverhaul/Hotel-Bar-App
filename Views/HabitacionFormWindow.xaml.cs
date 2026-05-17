using HotelApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace HotelApp.Views
{
    public partial class HabitacionFormWindow : Window
    {
        private readonly Habitacion? _habitacionExistente;
        public bool Guardado { get; private set; } = false;

        // Constructor para NUEVA habitación
        public HabitacionFormWindow()
        {
            InitializeComponent();
            _habitacionExistente = null;
        }

        // Constructor para EDITAR habitación
        public HabitacionFormWindow(Habitacion habitacion)
        {
            InitializeComponent();
            _habitacionExistente = habitacion;
            TxtTituloForm.Text = "Editar Habitación";
            TxtNumero.Text = habitacion.HabitacionNumero.ToString();
            TxtNombre.Text = habitacion.HabitacionNombre;
            TxtPrecioHora.Text = habitacion.HabitacionPrecioHora.ToString("F0");
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left) DragMove();
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e) => Close();

        private async void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            TxtMensaje.Visibility = Visibility.Collapsed;
            BtnGuardar.IsEnabled = false;

            // Validaciones
            if (!int.TryParse(TxtNumero.Text, out int numero) || numero <= 0)
            { MostrarError("El número debe ser un entero mayor a 0."); return; }

            if (string.IsNullOrWhiteSpace(TxtNombre.Text))
            { MostrarError("El nombre es obligatorio."); return; }

            if (!decimal.TryParse(TxtPrecioHora.Text, out decimal precio) || precio <= 0)
            { MostrarError("El precio debe ser un número válido mayor a 0."); return; }

            // Verificar número duplicado
            var numeroExiste = await App.DbContext.Habitaciones
                .AnyAsync(h => h.HabitacionNumero == numero
                            && (_habitacionExistente == null || h.Id != _habitacionExistente.Id));

            if (numeroExiste)
            { MostrarError("Ya existe una habitación con ese número."); return; }

            if (_habitacionExistente == null)
            {
                var nueva = new Habitacion
                {
                    HabitacionNumero = numero,
                    HabitacionNombre = TxtNombre.Text.Trim(),
                    HabitacionPrecioHora = precio,
                    HabitacionDisponible = true
                };
                App.DbContext.Habitaciones.Add(nueva);
            }
            else
            {
                _habitacionExistente.HabitacionNumero = numero;
                _habitacionExistente.HabitacionNombre = TxtNombre.Text.Trim();
                _habitacionExistente.HabitacionPrecioHora = precio;
            }

            await App.DbContext.SaveChangesAsync();
            Guardado = true;
            Close();
        }

        private void MostrarError(string msg)
        {
            TxtMensaje.Text = msg;
            TxtMensaje.Foreground = new SolidColorBrush(
                System.Windows.Media.Color.FromRgb(192, 57, 43));
            TxtMensaje.Visibility = Visibility.Visible;
            BtnGuardar.IsEnabled = true;
        }
    }
}