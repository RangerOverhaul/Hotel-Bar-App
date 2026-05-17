using HotelApp.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace HotelApp.Views
{
    public partial class AjustesWindow : Window
    {
        public AjustesWindow()
        {
            InitializeComponent();
            CargarAjustes();
        }

        private async void CargarAjustes()
        {
            // Inactividad
            int minutos = await ConfigService.GetMinutosInactividadAsync(App.DbContext);
            TxtMinutosInactividad.Text = minutos.ToString();

            // Fuente
            int fuente = await ConfigService.GetTamanoFuenteAsync(App.DbContext);
            RbFuentePequeno.IsChecked = fuente == 0;
            RbFuenteNormal.IsChecked = fuente == 1;
            RbFuenteGrande.IsChecked = fuente == 2;

            // Cards
            int cards = await ConfigService.GetTamanoCardsAsync(App.DbContext);
            RbCardsCompacto.IsChecked = cards == 0;
            RbCardsNormal.IsChecked = cards == 1;
            RbCardsAmplio.IsChecked = cards == 2;
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left) DragMove();
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e) => Close();

        private async void BtnGuardarInactividad_Click(object sender, RoutedEventArgs e)
        {
            TxtMensajeInactividad.Visibility = Visibility.Collapsed;

            if (!int.TryParse(TxtMinutosInactividad.Text, out int minutos)
                || minutos < 1 || minutos > 120)
            {
                TxtMensajeInactividad.Text = "Ingresa un valor entre 1 y 120 minutos.";
                TxtMensajeInactividad.Foreground = new SolidColorBrush(
                    Color.FromRgb(192, 57, 43));
                TxtMensajeInactividad.Visibility = Visibility.Visible;
                return;
            }

            await ConfigService.SetMinutosInactividadAsync(App.DbContext, minutos);

            // Reiniciar el timer con el nuevo valor
            App.IniciarTimerInactividad();

            TxtMensajeInactividad.Text = $"✓ Guardado. Sesión se bloqueará tras {minutos} min de inactividad.";
            TxtMensajeInactividad.Foreground = new SolidColorBrush(
                Color.FromRgb(109, 191, 62));
            TxtMensajeInactividad.Visibility = Visibility.Visible;
        }

        private async void BtnAplicarFuente_Click(object sender, RoutedEventArgs e)
        {
            int valor = RbFuentePequeno.IsChecked == true ? 0
                      : RbFuenteGrande.IsChecked == true ? 2 : 1;

            await ConfigService.SetTamanoFuenteAsync(App.DbContext, valor);
            App.AplicarConfigVisual();

            MostrarMensaje(TxtMensajeFuente, "✓ Tamaño de fuente aplicado.", true);
        }

        private async void BtnAplicarCards_Click(object sender, RoutedEventArgs e)
        {
            int valor = RbCardsCompacto.IsChecked == true ? 0
                      : RbCardsAmplio.IsChecked == true ? 2 : 1;

            await ConfigService.SetTamanoCardsAsync(App.DbContext, valor);
            App.AplicarConfigVisual();

            MostrarMensaje(TxtMensajeCards, "✓ Tamaño de cards aplicado.", true);
        }

        private void MostrarMensaje(TextBlock txt, string msg, bool exito)
        {
            txt.Text = msg;
            txt.Foreground = new SolidColorBrush(exito
                ? Color.FromRgb(109, 191, 62)
                : Color.FromRgb(192, 57, 43));
            txt.Visibility = Visibility.Visible;
        }
    }
}