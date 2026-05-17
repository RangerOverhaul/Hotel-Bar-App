using HotelApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace HotelApp.Views
{
    public partial class ProductoFormWindow : Window
    {
        private readonly Producto? _productoExistente;
        public bool Guardado { get; private set; } = false;

        // Constructor para NUEVO producto
        public ProductoFormWindow()
        {
            InitializeComponent();
            _productoExistente = null;
        }

        // Constructor para EDITAR producto
        public ProductoFormWindow(Producto producto)
        {
            InitializeComponent();
            _productoExistente = producto;
            TxtTituloForm.Text = "Editar Producto";
            TxtNombre.Text = producto.ProductoNombre;
            TxtCodigo.Text = producto.ProductoCodigo;
            TxtPrecio.Text = producto.ProductoPrecio.ToString("F0");
            TxtCantidad.Text = producto.ProductoCantidadDisponible.ToString();
            TxtDescripcion.Text = producto.ProductoDescripcion;
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left) DragMove();
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private async void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            TxtMensaje.Visibility = Visibility.Collapsed;
            BtnGuardar.IsEnabled = false;

            // Validaciones
            if (string.IsNullOrWhiteSpace(TxtNombre.Text))
            { MostrarError("El nombre es obligatorio."); return; }

            if (string.IsNullOrWhiteSpace(TxtCodigo.Text))
            { MostrarError("El código es obligatorio."); return; }

            if (!decimal.TryParse(TxtPrecio.Text, out decimal precio) || precio < 0)
            { MostrarError("El precio debe ser un número válido."); return; }

            if (!int.TryParse(TxtCantidad.Text, out int cantidad) || cantidad < 0)
            { MostrarError("La cantidad debe ser un número válido."); return; }

            // Verificar código duplicado
            var codigoExiste = await App.DbContext.Productos
                .AnyAsync(p => p.ProductoCodigo == TxtCodigo.Text.Trim()
                            && (_productoExistente == null || p.Id != _productoExistente.Id));

            if (codigoExiste)
            { MostrarError("Ya existe un producto con ese código."); return; }

            if (_productoExistente == null)
            {
                // Crear nuevo
                var nuevo = new Producto
                {
                    ProductoNombre = TxtNombre.Text.Trim(),
                    ProductoCodigo = TxtCodigo.Text.Trim(),
                    ProductoPrecio = precio,
                    ProductoCantidadDisponible = cantidad,
                    ProductoDescripcion = TxtDescripcion.Text.Trim()
                };
                App.DbContext.Productos.Add(nuevo);
            }
            else
            {
                // Editar existente
                _productoExistente.ProductoNombre = TxtNombre.Text.Trim();
                _productoExistente.ProductoCodigo = TxtCodigo.Text.Trim();
                _productoExistente.ProductoPrecio = precio;
                _productoExistente.ProductoCantidadDisponible = cantidad;
                _productoExistente.ProductoDescripcion = TxtDescripcion.Text.Trim();
            }

            await App.DbContext.SaveChangesAsync();
            Guardado = true;
            Close();
        }

        private void MostrarError(string mensaje)
        {
            TxtMensaje.Text = mensaje;
            TxtMensaje.Foreground = new SolidColorBrush(
                System.Windows.Media.Color.FromRgb(192, 57, 43));
            TxtMensaje.Visibility = Visibility.Visible;
            BtnGuardar.IsEnabled = true;
        }
    }
}