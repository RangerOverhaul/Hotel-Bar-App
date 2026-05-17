using HotelApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace HotelApp.Views
{
    public partial class UsuarioFormWindow : Window
    {
        public bool Guardado { get; private set; } = false;

        public UsuarioFormWindow()
        {
            InitializeComponent();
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

            if (string.IsNullOrWhiteSpace(TxtContrasena.Password) || TxtContrasena.Password.Length < 6)
            { MostrarError("La contraseña debe tener al menos 6 caracteres."); return; }

            var existe = await App.DbContext.Users
                .AnyAsync(u => u.Cedula == TxtCedula.Text.Trim());
            if (existe)
            { MostrarError("Ya existe un usuario con esa cédula."); return; }

            var supervisor = new User
            {
                Nombre = TxtNombre.Text.Trim(),
                Cedula = TxtCedula.Text.Trim(),
                Telefono = TxtTelefono.Text.Trim(),
                Contrasena = BCrypt.Net.BCrypt.HashPassword(TxtContrasena.Password),
                IsAdmin = false
            };

            App.DbContext.Users.Add(supervisor);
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