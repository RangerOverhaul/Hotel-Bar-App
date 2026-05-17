using HotelApp;
using System.Windows;
using System.Windows.Input;

namespace HotelApp.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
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

        private void Input_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                BtnLogin_Click(sender, e);
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            BtnLogin.IsEnabled = false;
            TxtError.Visibility = Visibility.Collapsed;

            var (success, message) = await App.AuthService.LoginAsync(
                TxtCedula.Text,
                TxtContrasena.Password
            );

            if (success)
            {
                App.IniciarTimerInactividad();
                var mainWindow = new MainWindow();
                mainWindow.Show();
                Close();
            }
            else
            {
                TxtError.Text = message;
                TxtError.Visibility = Visibility.Visible;
                BtnLogin.IsEnabled = true;
            }
        }
    }
}