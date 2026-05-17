using HotelApp.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace HotelApp.Views
{
    public partial class HistorialDetalleWindow : Window
    {
        private class ProductoDetalleItem
        {
            public string Nombre { get; set; } = string.Empty;
            public int Cantidad { get; set; }
            public decimal Subtotal { get; set; }
        }

        private class CoverDetalleItem
        {
            public string Descripcion { get; set; } = string.Empty;
            public decimal Valor { get; set; }
        }

        public HistorialDetalleWindow(HistorialDiaViewModel visita)
        {
            InitializeComponent();
            _ = CargarDetalle(visita);
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left) DragMove();
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e) => Close();

        private async System.Threading.Tasks.Task CargarDetalle(HistorialDiaViewModel visita)
        {
            TxtTitulo.Text = $"HAB. #{visita.HabitacionNumero} — {visita.HabitacionNombre.ToUpper()}";
            TxtAlfitrionNombre.Text = visita.AlfitrionNombre;
            TxtEntrada.Text = visita.HoraEntrada.ToString("dd/MM/yyyy HH:mm");
            TxtSalida.Text = visita.HoraSalida.HasValue
                ? visita.HoraSalida.Value.ToString("dd/MM/yyyy HH:mm")
                : "En curso";

            if (visita.HoraSalida.HasValue)
            {
                var diff = visita.HoraSalida.Value - visita.HoraEntrada;
                TxtDuracion.Text = diff.TotalHours >= 1
                    ? $"{(int)diff.TotalHours}h {diff.Minutes}m"
                    : $"{diff.Minutes}m";
            }
            else
            {
                TxtDuracion.Text = "En curso";
            }

            // Productos
            var pedidos = await App.DbContext.AlfitrionProductos
                .Include(ap => ap.Producto)
                .Where(ap => ap.AlfitrionId == visita.AlfitrionId
                          && ap.HabitacionId == visita.HabitacionId
                          && ap.CompraFecha >= visita.HoraEntrada)
                .Select(ap => new ProductoDetalleItem
                {
                    Nombre = ap.Producto.ProductoNombre,
                    Cantidad = ap.CompraCantidad,
                    Subtotal = ap.CompraTotal
                })
                .ToListAsync();

            ListaProductosDetalle.ItemsSource = pedidos;
            TxtSinProductos.Visibility = pedidos.Count == 0
                ? Visibility.Visible : Visibility.Collapsed;

            // Covers
            var covers = await App.DbContext.Covers
                .Where(c => c.AlfitrionId == visita.AlfitrionId
                         && c.HabitacionId == visita.HabitacionId
                         && c.CoverFecha >= visita.HoraEntrada)
                .Select(c => new CoverDetalleItem
                {
                    Descripcion = c.CoverDescripcion,
                    Valor = c.CoverValor
                })
                .ToListAsync();

            ListaCoversDetalle.ItemsSource = covers;
            TxtSinCovers.Visibility = covers.Count == 0
                ? Visibility.Visible : Visibility.Collapsed;

            // Total
            // Cargar habitación para calcular total por horas
            var habitacion = await App.DbContext.Habitaciones
                .FirstOrDefaultAsync(h => h.Id == visita.HabitacionId);

            decimal totalHabitacion = 0;
            string desgloseHab = "—";

            if (habitacion != null && visita.HoraSalida.HasValue)
            {
                double horasExactas = (visita.HoraSalida.Value - visita.HoraEntrada).TotalHours;
                int horasCobrar = Math.Max(1, (int)Math.Ceiling(horasExactas));
                totalHabitacion = horasCobrar * habitacion.HabitacionPrecioHora;
                desgloseHab = $"${totalHabitacion:F0} ({horasCobrar}h)";
            }

            decimal totalProductos = pedidos.Sum(p => p.Subtotal);
            decimal totalCovers = covers.Sum(c => c.Valor);
            decimal subtotal = totalProductos + totalCovers + totalHabitacion;
            decimal descuento = visita.Descuento;
            decimal total = subtotal - descuento;

            // Llenar desglose
            TxtDesgHabitacion.Text = desgloseHab;
            TxtDesgProductos.Text = $"${totalProductos:F0}";
            TxtDesgCovers.Text = $"${totalCovers:F0}";
            TxtDesgSubtotal.Text = $"${subtotal:F0}";
            TxtTotalGeneral.Text = $"${total:F0}";

            if (descuento > 0)
            {
                TxtDesgDescuento.Text = $"-${descuento:F0}";
                FilaDescuento.Visibility = Visibility.Visible;
            }

            // Notas
            if (!string.IsNullOrWhiteSpace(visita.Notas))
            {
                TxtNotasDetalle.Text = visita.Notas;
                PanelNotas.Visibility = Visibility.Visible;
            }
        }
    }
}