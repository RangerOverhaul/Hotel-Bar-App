using HotelApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace HotelApp.Views
{
    public partial class ConsumosWindow : Window
    {
        private readonly Habitacion _habitacion;
        private readonly AlfitrionHabitacion _asignacion;

        private class ProductoConsumoItem
        {
            public int Id { get; set; }
            public string Nombre { get; set; } = string.Empty;
            public int Cantidad { get; set; }
            public decimal Total { get; set; }
        }

        private class CoverConsumoItem
        {
            public int Id { get; set; }
            public string Descripcion { get; set; } = string.Empty;
            public decimal Valor { get; set; }
        }

        public ConsumosWindow(Habitacion habitacion, AlfitrionHabitacion asignacion)
        {
            InitializeComponent();
            _habitacion = habitacion;
            _asignacion = asignacion;

            TxtTitulo.Text = $"HAB. #{habitacion.HabitacionNumero} — {asignacion.Cliente.AlfitrionNombre.ToUpper()}";

            CargarTodosProductos();
            ActualizarConsumidos();
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left) DragMove();
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e) => Close();

        // ── Buscador de productos ──
        private async void TxtBuscarProducto_TextChanged(
            object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            string texto = TxtBuscarProducto.Text.Trim();

            // Limpiar selección si borra el texto
            if (string.IsNullOrEmpty(texto))
            {
                PanelResultadosProducto.Visibility = Visibility.Collapsed;

                return;
            }

            if (texto.Length < 2) return;

            var productos = await App.DbContext.Productos
                .Where(p => p.ProductoNombre.Contains(texto))
                .Take(8)
                .ToListAsync();

            if (productos.Any())
            {
                ListaResultadosProducto.ItemsSource = productos;
                PanelResultadosProducto.Visibility = Visibility.Visible;

            }
            else
            {
                PanelResultadosProducto.Visibility = Visibility.Collapsed;
            }
        }

        // ── Seleccionar producto del dropdown ──
        private async void ItemProductoBusqueda_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is not System.Windows.Controls.Border b
                || b.DataContext is not Producto producto) return;

            // Cerrar dropdown
            PanelResultadosProducto.Visibility = Visibility.Collapsed;
            TxtBuscarProducto.Text = string.Empty;

            // Mismo flujo que la lista directa
            var dialog = new CantidadDialogWindow(producto.ProductoNombre, producto.ProductoPrecio)
            {
                Owner = this
            };
            dialog.ShowDialog();

            if (!dialog.Confirmado) return;

            var pedido = new AlfitrionProducto
            {
                AlfitrionId = _asignacion.AlfitrionId,
                HabitacionId = _habitacion.Id,
                ProductoId = producto.Id,
                CompraCantidad = dialog.Cantidad,
                CompraTotal = producto.ProductoPrecio * dialog.Cantidad,
                CompraFecha = DateTime.Now
            };

            App.DbContext.AlfitrionProductos.Add(pedido);
            await App.DbContext.SaveChangesAsync();

            ActualizarConsumidos();
        }

        // ── Agregar cover ──
        private async void BtnAgregarCover_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtCoverDescripcion.Text))
            {
                MessageBox.Show("Ingresa una descripción para el cover.",
                    "Campo requerido", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(TxtCoverValor.Text, out decimal valor) || valor <= 0)
            {
                MessageBox.Show("Ingresa un valor válido.",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var cover = new Cover
            {
                AlfitrionId = _asignacion.AlfitrionId,
                HabitacionId = _habitacion.Id,
                CoverDescripcion = TxtCoverDescripcion.Text.Trim(),
                CoverValor = valor,
                CoverFecha = DateTime.Now
            };

            App.DbContext.Covers.Add(cover);
            await App.DbContext.SaveChangesAsync();

            TxtCoverDescripcion.Text = string.Empty;
            TxtCoverValor.Text = string.Empty;

            ActualizarConsumidos();
        }

        // ── Eliminar producto consumido ──
        private async void BtnEliminarProducto_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not System.Windows.Controls.Button btn) return;
            if (btn.Tag is not int id) return;

            var confirm = MessageBox.Show(
                "¿Eliminar este producto del registro?",
                "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (confirm != MessageBoxResult.Yes) return;

            var pedido = await App.DbContext.AlfitrionProductos.FindAsync(id);
            if (pedido != null)
            {
                App.DbContext.AlfitrionProductos.Remove(pedido);
                await App.DbContext.SaveChangesAsync();
                ActualizarConsumidos();
            }
        }

        // ── Eliminar cover ──
        private async void BtnEliminarCover_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not System.Windows.Controls.Button btn) return;
            if (btn.Tag is not int id) return;

            var confirm = MessageBox.Show(
                "¿Eliminar este cover del registro?",
                "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (confirm != MessageBoxResult.Yes) return;

            var cover = await App.DbContext.Covers.FindAsync(id);
            if (cover != null)
            {
                App.DbContext.Covers.Remove(cover);
                await App.DbContext.SaveChangesAsync();
                ActualizarConsumidos();
            }
        }

        // ── Actualizar listas de consumidos ──
        private async void ActualizarConsumidos()
        {
            // Productos
            var pedidos = await App.DbContext.AlfitrionProductos
                .Include(ap => ap.Producto)
                .Where(ap => ap.AlfitrionId == _asignacion.AlfitrionId
                          && ap.HabitacionId == _habitacion.Id
                          && ap.CompraFecha >= _asignacion.AlfitrionHabitacionHoraEntrada)
                .OrderBy(ap => ap.CompraFecha)
                .ToListAsync();

            var productosItems = pedidos.Select(p => new ProductoConsumoItem
            {
                Id = p.Id,
                Nombre = p.Producto.ProductoNombre,
                Cantidad = p.CompraCantidad,
                Total = p.CompraTotal
            }).ToList();

            TablaProductosConsumidos.ItemsSource = productosItems;

            // Covers
            var covers = await App.DbContext.Covers
                .Where(c => c.AlfitrionId == _asignacion.AlfitrionId
                         && c.HabitacionId == _habitacion.Id
                         && c.CoverFecha >= _asignacion.AlfitrionHabitacionHoraEntrada)
                .OrderBy(c => c.CoverFecha)
                .ToListAsync();

            var coversItems = covers.Select(c => new CoverConsumoItem
            {
                Id = c.Id,
                Descripcion = c.CoverDescripcion,
                Valor = c.CoverValor
            }).ToList();

            ListaCoversConsumidos.ItemsSource = coversItems;

            // Total
            decimal total = productosItems.Sum(p => p.Total)
                          + coversItems.Sum(c => c.Valor);
            TxtTotalGeneral.Text = $"${total:F0}";
        }

        // ── Carga lista completa de productos ──
        private async void CargarTodosProductos()
        {
            var productos = await App.DbContext.Productos
                .OrderBy(p => p.ProductoNombre)
                .ToListAsync();

            ListaTodosProductos.ItemsSource = productos;
        }

        // ── Click directo en producto de la lista ──
        private async void ProductoLista_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is not System.Windows.Controls.Border b
                || b.DataContext is not Producto producto) return;

            // Pedir cantidad
            var cantidadDialog = new CantidadDialogWindow(producto.ProductoNombre, producto.ProductoPrecio)
            {
                Owner = this
            };
            cantidadDialog.ShowDialog();

            if (!cantidadDialog.Confirmado) return;

            var pedido = new AlfitrionProducto
            {
                AlfitrionId = _asignacion.AlfitrionId,
                HabitacionId = _habitacion.Id,
                ProductoId = producto.Id,
                CompraCantidad = cantidadDialog.Cantidad,
                CompraTotal = producto.ProductoPrecio * cantidadDialog.Cantidad,
                CompraFecha = DateTime.Now
            };

            App.DbContext.AlfitrionProductos.Add(pedido);
            await App.DbContext.SaveChangesAsync();

            ActualizarConsumidos();
        }
    }
}