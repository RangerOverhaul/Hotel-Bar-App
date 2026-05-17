using HotelApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace HotelApp.Views
{
    public partial class ClienteFormWindow : Window
    {
        public Cliente? ClienteCreado { get; private set; }

        // Cédula pre-cargada si venía de la búsqueda
        public ClienteFormWindow(string cedulaInicial = "")
        {
            InitializeComponent();
            if (!string.IsNullOrEmpty(cedulaInicial))
                TxtCedula.Text = cedulaInicial;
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

            if (string.IsNullOrWhiteSpace(TxtNombre.Text))
            { MostrarError("El nombre es obligatorio."); return; }

            if (string.IsNullOrWhiteSpace(TxtCedula.Text))
            { MostrarError("La cédula es obligatoria."); return; }

            if (!int.TryParse(TxtAcompanantes.Text, out int acomp) || acomp < 0)
            { MostrarError("El número de acompañantes debe ser 0 o mayor."); return; }

            var existe = await App.DbContext.Clientes
                .AnyAsync(c => c.AlfitrionCedula == TxtCedula.Text.Trim());
            if (existe)
            { MostrarError("Ya existe un alfitrión con esa cédula."); return; }

            var cliente = new Cliente
            {
                AlfitrionNombre = TxtNombre.Text.Trim(),
                AlfitrionCedula = TxtCedula.Text.Trim(),
                AlfitrionNumeroTelefono = TxtTelefono.Text.Trim(),
                AlfitrionAcompanantesNumero = acomp
            };

            App.DbContext.Clientes.Add(cliente);
            await App.DbContext.SaveChangesAsync();

            ClienteCreado = cliente;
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