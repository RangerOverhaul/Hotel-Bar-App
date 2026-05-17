using System.Windows;
using System.Windows.Input;

namespace HotelApp.Views
{
    public partial class CantidadDialogWindow : Window
    {
        public bool Confirmado { get; private set; } = false;
        public int Cantidad { get; private set; } = 1;

        public CantidadDialogWindow(string nombreProducto, decimal precio)
        {
            InitializeComponent();
            TxtNombreProducto.Text = nombreProducto;
            TxtPrecioProducto.Text = $"${precio:F0} c/u";
            TxtCantidad.Focus();
            TxtCantidad.SelectAll();
        }

        private void TxtCantidad_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) Confirmar();
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e) => Close();

        private void BtnConfirmar_Click(object sender, RoutedEventArgs e) => Confirmar();

        private void Confirmar()
        {
            if (!int.TryParse(TxtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingresa una cantidad válida.",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Cantidad = cantidad;
            Confirmado = true;
            Close();
        }
    }
}