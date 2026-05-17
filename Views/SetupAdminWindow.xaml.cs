using HotelApp;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace HotelApp.Views
{
    public partial class SetupAdminWindow : Window
    {
        public SetupAdminWindow()
        {
            InitializeComponent();
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                DragMove();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private async void BtnCrear_Click(object sender, RoutedEventArgs e)
        {
            BtnCrear.IsEnabled = false;
            TxtMensaje.Visibility = Visibility.Collapsed;

            var (success, message) = await App.AuthService.CreateAdminAsync(
                TxtNombre.Text,
                TxtCedula.Text,
                TxtTelefono.Text,
                TxtContrasena.Password
            );

            if (success)
            {
                TxtMensaje.Text = message;
                TxtMensaje.Foreground = new SolidColorBrush(Color.FromRgb(193, 168, 76));
                TxtMensaje.Visibility = Visibility.Visible;

                // Pequeña pausa para que el usuario vea el mensaje y luego va al Login
                await System.Threading.Tasks.Task.Delay(1200);

                var loginWindow = new LoginWindow();
                loginWindow.Show();
                Close();
            }
            else
            {
                TxtMensaje.Text = message;
                TxtMensaje.Foreground = new SolidColorBrush(Color.FromRgb(192, 57, 43));
                TxtMensaje.Visibility = Visibility.Visible;
                BtnCrear.IsEnabled = true;
            }
        }
    }
}